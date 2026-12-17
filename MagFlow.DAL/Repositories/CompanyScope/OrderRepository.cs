using System.Data;
using MagFlow.DAL.Repositories.CompanyScope.Interfaces;
using MagFlow.Domain.CompanyScope;
using MagFlow.EF;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MagFlow.DAL.Repositories.CompanyScope
{
    public partial class OrderRepository : BaseCompanyRepository<Order, OrderRepository>, IOrderRepository
    {
        public OrderRepository(ICoreDbContextFactory coreContextFactory,
            ICompanyDbContextFactory companyContextFactory,
            ILogger<OrderRepository> logger) : base(coreContextFactory, companyContextFactory, logger)
        {
        }

        public async Task<IReadOnlyList<OrderTypeOption>> GetActiveOrderTypes()
        {
            await using var context = _companyContextFactory.CreateDbContext();
            return await context.OrderTypes.Where(type => type.IsActive && type.Kind != OrderKind.Unknown)
                .OrderBy(type => type.Kind)
                .Select(type => new OrderTypeOption(type.Id, type.Kind))
                .ToListAsync();
        }

        public async Task<IReadOnlyList<OrderLookupOption>> GetOrderContractors()
        {
            await using var context = _companyContextFactory.CreateDbContext();
            return await AvailableContractors(context).OrderBy(contractor => contractor.Name)
                .Select(contractor => new OrderLookupOption(contractor.Id, contractor.Name))
                .ToListAsync();
        }

        public async Task<IReadOnlyList<OrderLookupOption>> GetOrderWarehouses()
        {
            await using var context = _companyContextFactory.CreateDbContext();
            return await AvailableWarehouses(context).OrderBy(warehouse => warehouse.Name)
                .Select(warehouse => new OrderLookupOption(warehouse.Id, warehouse.Name))
                .ToListAsync();
        }

        public async Task<IReadOnlyList<OrderLookupOption>> SearchOriginalOrders(string? search, CancellationToken cancellationToken)
        {
            await using var context = _companyContextFactory.CreateDbContext();
            var query = context.Orders.Where(order => order.RemovedAt == null &&
                order.OrderType != null && order.OrderType.Kind != OrderKind.Complaint);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(order => order.OrderNumber.Contains(term) ||
                    (order.Contractor != null && order.Contractor.Name.Contains(term)));
            }

            return await query.OrderByDescending(order => order.Id).Take(25)
                .Select(order => new OrderLookupOption(order.Id, order.OrderNumber))
                .ToListAsync(cancellationToken);
        }

        private static IQueryable<OrderItem> ItemsForOrder(CompanyDbContext context, int orderId) =>
            context.OrderItems.AsNoTracking().Where(item => item.OrderId == orderId);

        public async Task<IReadOnlyList<OrderItemTotalDTO>> GetOrderItemTotals(int orderId)
        {
            await using var context = _companyContextFactory.CreateDbContext();
            return await ItemsForOrder(context, orderId)
                .GroupBy(item => new
                {
                    UnitId = item.UnitId ?? item.Product!.UnitId,
                    Symbol = item.UnitId != null ? item.Unit!.Symbol : item.Product!.Unit!.Symbol,
                    item.Currency,
                    item.VatRate
                })
                .Select(group => new OrderItemTotalDTO(
                    group.Key.UnitId, group.Key.Symbol, group.Key.Currency, group.Key.VatRate,
                    group.Count(), group.Sum(item => item.Quantity),
                    group.Sum(item => item.Price * item.Quantity + (item.ServiceValue ?? 0m)),
                    group.Any(item => item.ItemId != null)))
                .ToListAsync();
        }

        public async Task<IReadOnlyList<OrderItem>> GetOrderItems(int orderId, int offset, int limit, CancellationToken cancellationToken)
        {
            await using var context = _companyContextFactory.CreateDbContext();
            return await ItemsForOrder(context, orderId).AsSplitQuery()
                .OrderBy(item => item.Id)
                .Skip(offset).Take(limit)
                .Include(item => item.Order).ThenInclude(order => order!.OrderType)
                .Include(item => item.Unit)
                .Include(item => item.Warehouse).Include(item => item.Sector).Include(item => item.Row).Include(item => item.Slot)
                .Include(item => item.Item).ThenInclude(stock => stock!.Warehouse)
                .Include(item => item.Item).ThenInclude(stock => stock!.Sector)
                .Include(item => item.Item).ThenInclude(stock => stock!.Row)
                .Include(item => item.Item).ThenInclude(stock => stock!.Slot)
                .Include(item => item.Parameters)
                .Include(item => item.Product).ThenInclude(product => product!.Parameters.Where(p => p.RemovedAt == null))
                    .ThenInclude(p => p.Parameter).ThenInclude(p => p!.Unit)
                .Include(item => item.Product).ThenInclude(product => product!.Unit)
                .Include(item => item.Product).ThenInclude(product => product!.Type)
                .Include(item => item.Product).ThenInclude(product => product!.Category)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> IsOrderContractorAvailable(int id)
        {
            await using var context = _companyContextFactory.CreateDbContext();
            return await AvailableContractors(context).AnyAsync(contractor => contractor.Id == id);
        }

        public async Task<bool> IsOrderWarehouseAvailable(int id)
        {
            await using var context = _companyContextFactory.CreateDbContext();
            return await AvailableWarehouses(context).AnyAsync(warehouse => warehouse.Id == id);
        }

        public async Task<Enums.Result> ArchiveNewOrders(IReadOnlyCollection<int> ids)
        {
            try
            {
                await using var context = _companyContextFactory.CreateDbContext();
                await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                var orders = await context.Orders.Where(order => ids.Contains(order.Id) && order.RemovedAt == null &&
                    order.Status == Enums.EntityStatus.New && !order.Deliveries.Any() && !order.Documents.Any() &&
                    !context.Set<Document>().Any(document => document.OrderId == order.Id) &&
                    !context.Set<Process>().Any(process => process.OrderId == order.Id) &&
                    !context.Orders.Any(related => related.OriginalOrderId == order.Id)).ToListAsync();

                if (orders.Count != ids.Count)
                    return Enums.Result.Error;

                var now = DateTime.UtcNow;
                foreach (var order in orders)
                {
                    order.RemovedAt = now;
                    order.ChangeStatus(Enums.EntityStatus.Deleted);
                }

                await context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Enums.Result.Success;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Could not archive orders");
                return Enums.Result.Error;
            }
        }

        private static IQueryable<Contractor> AvailableContractors(CompanyDbContext context) =>
            context.Set<Contractor>().Where(contractor => contractor.RemovedAt == null &&
                contractor.Status != Enums.EntityStatus.Inactive && contractor.Status != Enums.EntityStatus.Deleted);

        private static IQueryable<Warehouse> AvailableWarehouses(CompanyDbContext context) =>
            context.Set<Warehouse>().Where(warehouse => warehouse.RemovedAt == null &&
                warehouse.Status != Enums.EntityStatus.Inactive && warehouse.Status != Enums.EntityStatus.Deleted);
    }
}
