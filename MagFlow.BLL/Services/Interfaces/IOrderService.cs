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
        Task<(Enums.Result Result, int? OrderId)> AddOrder(OrderFormModel model);
    }
}
