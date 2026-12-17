using MagFlow.Domain.CompanyScope;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.FormModels;

namespace MagFlow.BLL.Services.Interfaces
{
    public interface IOrderService : IBaseCompanyService<Order, OrderDTO>
    {
        Task<IReadOnlyList<OrderTypeOption>> GetActiveOrderTypes();
        Task<IReadOnlyList<OrderLookupOption>> GetOrderContractors();
        Task<IReadOnlyList<OrderLookupOption>> GetOrderWarehouses();
        Task<IReadOnlyList<OrderLookupOption>> SearchOriginalOrders(string? search, CancellationToken cancellationToken);
        Task<IReadOnlyList<OrderItemDTO>> GetOrderItems(int orderId, int offset, int limit, CancellationToken cancellationToken);
        Task<IReadOnlyList<OrderItemTotalDTO>> GetOrderItemTotals(int orderId);
        Task<IReadOnlyList<OrderItemOption>> SearchOrderItems(int orderId, bool stock, string? search, CancellationToken token);
        Task<OrderItemError> SaveOrderItem(int orderId, OrderItemFormModel model);
        Task<OrderItemError> DeleteOrderItems(int orderId, int[] ids);
        Task<OrderItemError> SetOrderItemsDueDate(int orderId, int[] ids, DateTime date);
        Task<(Enums.Result Result, int? OrderId)> AddOrder(OrderFormModel model);
    }
}
