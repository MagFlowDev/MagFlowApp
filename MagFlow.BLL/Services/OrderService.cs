using FluentValidation;
using MagFlow.BLL.Mappers.Domain.CompanyScope;
using MagFlow.BLL.Services.Interfaces;
using MagFlow.DAL.Repositories.CompanyScope.Interfaces;
using MagFlow.Domain.CompanyScope;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.FormModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MagFlow.BLL.Services
{
    public class OrderService : BaseCompanyService<Order, OrderDTO>, IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly INetworkService _networkService;
        private readonly IValidator<OrderFormModel> _validator;

        public OrderService(IOrderRepository orderRepository, INetworkService networkService,
            IValidator<OrderFormModel> validator, ILogger<OrderService> logger) : base(orderRepository, networkService, logger)
        {
            _orderRepository = orderRepository;
            _networkService = networkService;
            _validator = validator;
        }

        public async Task<IReadOnlyList<OrderTypeOption>> GetActiveOrderTypes() =>
            await _orderRepository.GetActiveOrderTypes();

        public async Task<IReadOnlyList<OrderLookupOption>> GetOrderContractors() =>
            await _orderRepository.GetOrderContractors();

        public async Task<IReadOnlyList<OrderLookupOption>> GetOrderWarehouses() =>
            await _orderRepository.GetOrderWarehouses();

        public async Task<IReadOnlyList<OrderLookupOption>> SearchOriginalOrders(string? search, CancellationToken cancellationToken) =>
            await _orderRepository.SearchOriginalOrders(search, cancellationToken);

        public override async Task<OrderDTO?> GetEntityAsync(int id,
            Func<IQueryable<Order>, IQueryable<Order>>? includes = null)
        {
            IQueryable<Order> IncludeDetails(IQueryable<Order> query) => OrderDetails(includes?.Invoke(query) ?? query);
            var order = await _orderRepository.GetAsync(order => order.Id == id, IncludeDetails)
                ?? await _orderRepository.GetAsync(order => order.Id == id, IncludeDetails, archive: true);
            if (order is null)
                return null;

            try
            {
                var totals = await GetOrderItemTotals(id);
                return OrderMapper.ToDTO(order, totals);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load totals for order {OrderId}", id);
                return null;
            }
        }

        public async Task<IReadOnlyList<OrderItemTotalDTO>> GetOrderItemTotals(int orderId) =>
            await _orderRepository.GetOrderItemTotals(orderId);

        public async Task<IReadOnlyList<OrderItemDTO>> GetOrderItems(int orderId, int offset, int limit, CancellationToken cancellationToken)
        {
            var items = await _orderRepository.GetOrderItems(orderId, offset, limit, cancellationToken);
            return items.Select(OrderMapper.ToItemDTO).ToArray();
        }

        public async Task<IReadOnlyList<OrderItemOption>> SearchOrderItems(int orderId, bool stock, string? search, CancellationToken token) =>
            await _orderRepository.SearchOrderItems(orderId, stock, search, token);

        public async Task<OrderItemError> SaveOrderItem(int orderId, OrderItemFormModel model) =>
            await ChangeItems(userId => _orderRepository.SaveOrderItem(orderId, model, userId));

        public async Task<OrderItemError> DeleteOrderItems(int orderId, int[] ids) =>
            await ChangeItems(userId => _orderRepository.DeleteOrderItems(orderId, ids.Distinct().ToArray(), userId));

        public async Task<OrderItemError> SetOrderItemsDueDate(int orderId, int[] ids, DateTime date) =>
            await ChangeItems(userId => _orderRepository.SetOrderItemsDueDate(orderId, ids.Distinct().ToArray(), date.Date, userId));

        private async Task<OrderItemError> ChangeItems(Func<Guid, Task<OrderItemError>> change)
        {
            if (_networkService.GetUserId() is not Guid userId || userId == Guid.Empty)
                return OrderItemError.Failed;
            try
            {
                return await change(userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to modify order items");
                return OrderItemError.Failed;
            }
        }

        public override async Task<Enums.Result> DeleteEntity(OrderDTO dto) =>
            await _orderRepository.ArchiveNewOrders([dto.Id]);

        public override async Task<Enums.Result> DeleteEntities(List<OrderDTO> dtos)
        {
            var ids = dtos.Select(order => order.Id).Distinct().ToArray();
            return ids.Length == 0 ? Enums.Result.Error : await _orderRepository.ArchiveNewOrders(ids);
        }

        public async Task<(Enums.Result Result, int? OrderId)> AddOrder(OrderFormModel model)
        {
            if (_networkService.GetUserId() is not Guid userId || userId == Guid.Empty)
                return (Enums.Result.Error, null);

            var info = model.GeneralInformation;
            var orderTypes = await _orderRepository.GetActiveOrderTypes();
            var selectedType = orderTypes.FirstOrDefault(type => type.Id == info.OrderTypeId);
            if (selectedType is null)
                return (Enums.Result.Error, null);

            var kind = selectedType.Kind;
            info.Kind = kind;
            var validation = await _validator.ValidateAsync(model);
            if (!validation.IsValid)
                return (Enums.Result.Error, null);

            Order? originalOrder = null;
            if (kind == OrderKind.Complaint)
            {
                originalOrder = await _orderRepository.GetAsync(order => order.Id == info.OriginalOrderId &&
                    order.RemovedAt == null && order.OrderType != null && order.OrderType.Kind != OrderKind.Complaint);
                if (originalOrder is null)
                    return (Enums.Result.Error, null);
            }

            var contractorId = kind.RequiresClient() ? info.ContractorId : originalOrder?.ContractorId;
            if (kind.RequiresClient() && contractorId is int clientId && !await _orderRepository.IsOrderContractorAvailable(clientId))
                return (Enums.Result.Error, null);

            var plan = model.Plan;
            var plannedWarehouseId = kind switch
            {
                OrderKind.Purchase => plan.WarehouseId,
                OrderKind.Internal => info.PlannedWarehouseId,
                _ => null
            };
            if (plannedWarehouseId is int warehouseId && !await _orderRepository.IsOrderWarehouseAvailable(warehouseId))
                return (Enums.Result.Error, null);

            var completionDate = kind.HasCompletionDate()
                ? (kind.HasPlan() ? plan.CompletionDate : info.CompletionDate)?.Date
                : null;
            var orderDate = info.OrderDate!.Value.Date;
            var receiptDate = kind == OrderKind.Purchase ? plan.ReceiptDate?.Date : null;
            var materialDate = kind == OrderKind.Service ? plan.MaterialDeliveryDate?.Date : null;
            if (completionDate < orderDate || receiptDate < orderDate || materialDate < orderDate)
                return (Enums.Result.Error, null);

            var order = new Order
            {
                OrderNumber = string.Empty,
                OrderTypeId = selectedType.Id,
                ContractorId = contractorId,
                OriginalOrderId = originalOrder?.Id,
                OrderDate = orderDate,
                ClientOrderNumber = contractorId.HasValue && kind != OrderKind.Complaint ? info.ClientOrderNumber?.Trim() : null,
                Note = info.Note?.Trim(),
                PlannedCompletionDate = completionDate,
                PlannedReceiptDate = receiptDate,
                PlannedMaterialDeliveryDate = materialDate,
                PlannedWarehouseId = plannedWarehouseId,
                RentalFrom = kind == OrderKind.Rental ? info.RentalFrom?.Date : null,
                RentalTo = kind == OrderKind.Rental ? info.RentalTo?.Date : null,
                Status = Enums.EntityStatus.New,
                CreatedAt = DateTime.UtcNow,
                CreatedById = userId
            };

            var result = await _orderRepository.AddAsync(order);
            return (result, result == Enums.Result.Success ? order.Id : null);
        }

        private static IQueryable<Order> OrderDetails(IQueryable<Order> query) => query
            .Include(order => order.Contractor).Include(order => order.OrderType)
            .Include(order => order.OriginalOrder).ThenInclude(order => order!.OrderType)
            .Include(order => order.PlannedWarehouse);
    }
}
