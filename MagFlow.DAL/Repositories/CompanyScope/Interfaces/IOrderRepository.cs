using MagFlow.Domain.CompanyScope;
using MagFlow.EF;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;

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
        Task<bool> IsOrderContractorAvailable(int id);
        Task<bool> IsOrderWarehouseAvailable(int id);
        Task<Enums.Result> ArchiveNewOrders(IReadOnlyCollection<int> ids);
    }
}
