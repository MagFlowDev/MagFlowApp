using MagFlow.Domain.CompanyScope;
using MagFlow.EF;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.FormModels;

namespace MagFlow.DAL.Repositories.CompanyScope.Interfaces
{
    public interface IOrderRepository : IRepository<Order, CompanyDbContext>
    {
        Task<IReadOnlyList<OrderTypeOption>> GetActiveOrderTypes();
        Task<IReadOnlyList<OrderLookupOption>> GetOrderContractors();
        Task<IReadOnlyList<OrderLookupOption>> GetOrderWarehouses();
        Task<IReadOnlyList<OrderLookupOption>> SearchOriginalOrders(string? search, CancellationToken cancellationToken);
        Task<IReadOnlyList<OrderItemTotalDTO>> GetOrderItemTotals(int orderId);
        Task<IReadOnlyList<OrderItem>> GetOrderItems(int orderId, int offset, int limit, CancellationToken cancellationToken);
        Task<IReadOnlyList<OrderItemOption>> SearchOrderItems(int orderId, bool stock, string? search, CancellationToken token);
        Task<OrderItemError> SaveOrderItem(int orderId, OrderItemFormModel model, Guid userId);
        Task<OrderItemError> DeleteOrderItems(int orderId, int[] ids, Guid userId);
        Task<OrderItemError> SetOrderItemsDueDate(int orderId, int[] ids, DateTime date, Guid userId);
        Task<bool> IsOrderContractorAvailable(int id);
        Task<bool> IsOrderWarehouseAvailable(int id);
        Task<Enums.Result> ArchiveNewOrders(IReadOnlyCollection<int> ids);
    }
}
