using System.Data;
using System.Text.Json;
using MagFlow.Domain.CompanyScope;
using MagFlow.EF;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Domain.CompanyScope;
using MagFlow.Shared.Models.FormModels;
using Microsoft.EntityFrameworkCore;

namespace MagFlow.DAL.Repositories.CompanyScope
{
    public partial class OrderRepository
    {
        private static IQueryable<Order> EditableOrders(CompanyDbContext context, int orderId) =>
            context.Orders.Where(o => o.Id == orderId && o.Status == Enums.EntityStatus.New &&
                o.RemovedAt == null && o.ConfirmedAt == null);

        public async Task<IReadOnlyList<OrderItemOption>> SearchOrderItems(int orderId, bool stock, string? search, CancellationToken token)
        {
            await using var db = _companyContextFactory.CreateDbContext();
            var order = await EditableOrders(db, orderId)
                .Select(o => new { o.OrderType!.Kind, o.OriginalOrderId }).SingleOrDefaultAsync(token);
            if (order is null)
                return [];

            const int limit = 30;
            var term = search?.Trim() ?? string.Empty;
            if (order.Kind == OrderKind.Complaint)
            {
                if (order.OriginalOrderId is not int sourceId)
                    return [];
                var lines = await ItemsForOrder(db, sourceId)
                    .Where(x => x.Product!.Name.Contains(term) || x.Item!.Code.Contains(term) || x.Id.ToString() == term)
                    .OrderBy(x => x.Id).Take(limit)
                    .Select(x => new { x.Id, x.ProductId, x.Product!.Name, x.ItemId, x.Item!.Code,
                        Status = x.ItemId != null ? x.Item.Status : x.Product.Status,
                        x.Quantity, Symbol = x.Unit!.Symbol ?? x.Product.Unit!.Symbol, x.Currency, x.VatRate })
                    .ToListAsync(token);
                return lines.Select(x => new OrderItemOption(x.ProductId, x.Name, x.ItemId, x.Code,
                    Available: x.Quantity, StockUnit: x.Symbol, SourceOrderItemId: x.Id, Status: x.Status,
                    Currency: x.Currency, VatRate: x.VatRate)).ToArray();
            }

            if (order.Kind.RequiresStockItem() || order.Kind == OrderKind.Internal && stock)
            {
                var items = await db.Items.AsNoTracking()
                    .Where(x => x.RemovedAt == null && x.Status == Enums.EntityStatus.Available && x.Quantity > 0 &&
                        x.Product!.RemovedAt == null && x.Product.IsActive &&
                        (x.Product.Name.Contains(term) || x.Code.Contains(term)))
                    .OrderBy(x => x.Product!.Name).ThenBy(x => x.Id).Take(limit)
                    .Select(x => new { x.Id, x.Code, x.ProductId, x.Product!.Name, x.Status, x.Quantity,
                        x.DefaultUnitId, x.DefaultUnit!.Symbol, x.Location, Warehouse = x.Warehouse!.Name,
                        Sector = x.Sector!.Name, Row = x.Row!.Name, Slot = x.Slot!.Name,
                        x.PurchasePrice, x.SellPrice, x.TaxRate, x.Currency })
                    .ToListAsync(token);
                return items.Select(x => new OrderItemOption(x.ProductId, x.Name, x.Id, x.Code,
                    x.Location ?? OrderItemLocation.Format(x.Warehouse, x.Sector, x.Row, x.Slot), x.Quantity,
                    x.Symbol, null, x.Status, x.PurchasePrice, x.SellPrice, x.TaxRate, x.Currency, x.DefaultUnitId)).ToArray();
            }

            var products = await db.Products.AsNoTracking().Where(p => p.RemovedAt == null && p.IsActive &&
                    (p.Name.Contains(term) || p.Code.Contains(term)))
                .OrderBy(p => p.Name).ThenBy(p => p.Id).Take(limit)
                .Select(p => new { p.Id, p.Name, p.Status }).ToListAsync(token);
            return products.Select(p => new OrderItemOption(p.Id, p.Name, Status: p.Status)).ToArray();
        }

        public Task<OrderItemError> DeleteOrderItems(int orderId, int[] ids, Guid userId) =>
            ChangeSelected(orderId, ids, null, userId);

        public Task<OrderItemError> SetOrderItemsDueDate(int orderId, int[] ids, DateTime date, Guid userId) =>
            ChangeSelected(orderId, ids, date, userId);

        private Task<OrderItemError> ChangeSelected(int orderId, int[] ids, DateTime? date, Guid userId) =>
            WriteItems(orderId, userId, async (db, order) =>
            {
                if (ids.Length == 0 || ids.Any(id => id <= 0))
                    return OrderItemError.Unavailable;
                if (date?.Date < order.OrderDate.Date)
                    return OrderItemError.InvalidDate;

                var lines = await db.OrderItems.Where(x => x.OrderId == orderId && ids.Contains(x.Id)).ToListAsync();
                if (lines.Count != ids.Length)
                    return OrderItemError.Unavailable;

                if (date.HasValue)
                {
                    foreach (var line in lines)
                        line.CompletionDate = date.Value.Date;
                }
                else
                {
                    if (await db.OrderDeliveryItems.AnyAsync(x => ids.Contains(x.OrderItemId)) ||
                        await db.OrderItems.AnyAsync(x => x.SourceOrderItemId.HasValue && ids.Contains(x.SourceOrderItemId.Value)))
                        return OrderItemError.InUse;
                    db.OrderItems.RemoveRange(lines);
                }
                return OrderItemError.None;
            });

        public Task<OrderItemError> SaveOrderItem(int orderId, OrderItemFormModel model, Guid userId) =>
            WriteItems(orderId, userId, async (db, order) =>
            {
                var choice = model.Choice;
                var kind = order.OrderType!.Kind;
                if (choice is null || kind == OrderKind.Unknown)
                    return OrderItemError.Unavailable;

                var line = model.Id == 0 ? new OrderItem { OrderId = orderId, ProductId = choice.ProductId,
                        ItemId = choice.ItemId, SourceOrderItemId = choice.SourceOrderItemId }
                    : await db.OrderItems.Include(x => x.Parameters)
                        .SingleOrDefaultAsync(x => x.Id == model.Id && x.OrderId == orderId);
                if (line is null || line.ProductId != choice.ProductId || line.ItemId != choice.ItemId ||
                    line.SourceOrderItemId != choice.SourceOrderItemId)
                    return OrderItemError.Unavailable;

                if (kind == OrderKind.Complaint)
                {
                    if (order.OriginalOrderId is not int sourceId ||
                        !await db.OrderItems.AnyAsync(x => x.Id == choice.SourceOrderItemId && x.OrderId == sourceId &&
                            x.ProductId == choice.ProductId && x.ItemId == choice.ItemId))
                        return OrderItemError.Unavailable;
                }
                else if (choice.SourceOrderItemId.HasValue ||
                    kind != OrderKind.Internal && kind.RequiresStockItem() != choice.ItemId.HasValue)
                    return OrderItemError.Unavailable;

                var product = await db.Products.AsNoTracking().AsSplitQuery()
                    .Include(p => p.Unit).ThenInclude(u => u!.RelatedUnits)
                    .Include(p => p.Parameters.Where(x => x.RemovedAt == null)).ThenInclude(x => x.Parameter)
                    .SingleOrDefaultAsync(p => p.Id == choice.ProductId && p.RemovedAt == null && p.IsActive);
                if (product?.Unit is not { RemovedAt: null } unit)
                    return OrderItemError.Unavailable;

                var parameters = product.Parameters.Where(p => p.Parameter is { RemovedAt: null })
                    .Select(p => new OrderItemValue(p.ParameterId, p.Parameter!.Name, null,
                        p.Parameter.ValueType, p.IsRequired, string.Empty)).ToList();
                var error = model.Validate(order.OrderDate, parameters);
                if (error != OrderItemError.None)
                    return error;

                var factor = UnitFactor(unit, model.UnitId);
                if (factor <= 0)
                    return OrderItemError.InvalidQuantity;
                var quantity = model.Quantity!.Value;
                if (line.ItemId is int itemId && kind != OrderKind.Complaint)
                {
                    var item = await db.Items.AsNoTracking().SingleOrDefaultAsync(x => x.Id == itemId &&
                        x.ProductId == product.Id && x.RemovedAt == null && x.Status == Enums.EntityStatus.Available);
                    if (item is null)
                        return OrderItemError.Unavailable;
                    if (model.Currency != (item.Currency ?? product.Currency ?? Enums.Currency.PLN))
                        return OrderItemError.InvalidPrice;
                    var stockFactor = UnitFactor(unit, item.DefaultUnitId);
                    if (stockFactor <= 0)
                        return OrderItemError.InvalidQuantity;
                    var others = await db.OrderItems.Where(x => x.OrderId == orderId && x.ItemId == itemId && x.Id != model.Id)
                        .Select(x => new { x.Quantity, x.UnitId }).ToListAsync();
                    var required = quantity / factor;
                    foreach (var other in others)
                    {
                        var otherFactor = UnitFactor(unit, other.UnitId ?? unit.Id);
                        if (otherFactor <= 0)
                            return OrderItemError.InvalidQuantity;
                        required += other.Quantity / otherFactor;
                    }
                    if (required > item.Quantity / stockFactor)
                        return OrderItemError.InsufficientStock;
                    line.PurchasePrice = item.PurchasePrice is decimal cost
                        ? decimal.Round(cost * stockFactor / factor, 4, MidpointRounding.AwayFromZero) : null;
                }
                else if (kind == OrderKind.Purchase)
                    line.PurchasePrice = model.PurchasePrice;

                var location = line.ItemId == null ? model.PlannedLocation : null;
                if (location != null && !await ValidLocation(db, location))
                    return OrderItemError.Unavailable;

                line.WarehouseId = location?.WarehouseId;
                line.SectorId = location?.SectorId;
                line.RowId = location?.RowId;
                line.SlotId = location?.SlotId;
                line.Quantity = quantity;
                line.UnitId = model.UnitId;
                line.SellingPrice = kind.UsesSellingPrice() ? model.SellingPrice : null;
                line.ServiceValue = kind.UsesServiceValue() ? model.ServiceValue : null;
                line.Price = (kind == OrderKind.Purchase ? line.PurchasePrice : line.SellingPrice) ?? 0m;
                line.CompletionDate = model.CompletionDate?.Date;
                line.Currency = model.Currency;
                line.VatRate = model.VatRate;
                line.Note = model.Note?.Trim();

                foreach (var parameter in parameters)
                {
                    var existing = line.Parameters.FirstOrDefault(x => x.ParameterId == parameter.ParameterId);
                    var value = model.Values.GetValueOrDefault(parameter.ParameterId)?.Trim() ?? string.Empty;
                    if (existing != null)
                        existing.Value = value;
                    else if (value.Length > 0)
                        line.Parameters.Add(new OrderItemParameter { ParameterId = parameter.ParameterId, Value = value });
                }
                if (model.Id == 0)
                    db.OrderItems.Add(line);
                return OrderItemError.None;
            });

        private static decimal UnitFactor(Unit unit, int id) => unit.Id == id ? 1m :
            unit.RelatedUnits.FirstOrDefault(u => u.Id == id && u.RemovedAt == null)?.ParentUnitConversionRate ?? 0m;

        private static async Task<bool> ValidLocation(CompanyDbContext db, OrderItemLocation location) =>
            await AvailableWarehouses(db).AnyAsync(w => w.Id == location.WarehouseId) &&
            (!location.SectorId.HasValue || await db.WarehouseSectors.AnyAsync(x => x.Id == location.SectorId &&
                x.WarehouseId == location.WarehouseId && x.RemovedAt == null)) &&
            (!location.RowId.HasValue || await db.WarehouseSectorRows.AnyAsync(x => x.Id == location.RowId &&
                x.SectorId == location.SectorId && x.RemovedAt == null)) &&
            (!location.SlotId.HasValue || await db.WarehouseSectorRowSlots.AnyAsync(x => x.Id == location.SlotId &&
                x.RowId == location.RowId && x.RemovedAt == null));

        private async Task<OrderItemError> WriteItems(int orderId, Guid userId,
            Func<CompanyDbContext, Order, Task<OrderItemError>> change)
        {
            await using var db = _companyContextFactory.CreateDbContext();
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var order = await EditableOrders(db, orderId).Include(o => o.OrderType).SingleOrDefaultAsync();
            if (order is null)
                return OrderItemError.Unavailable;

            var result = await change(db, order);
            if (result != OrderItemError.None)
                return result;

            var entries = db.ChangeTracker.Entries<OrderItem>().Where(x => x.State != EntityState.Unchanged)
                .Select(x => (x.Entity, x.State)).ToList();
            var changed = db.ChangeTracker.Entries<OrderItemParameter>().Where(x => x.State != EntityState.Unchanged)
                .Select(x => x.Entity.OrderItemId).ToArray();
            await db.SaveChangesAsync();
            var ids = entries.Select(x => x.Entity.Id).Concat(changed.Where(id => id > 0)).Distinct().ToArray();
            if (ids.Length > 0)
            {
                db.EntitiesHistory.Add(new EntityHistory
                {
                    EntityId = orderId, EntityType = Enums.HistoryEntityType.Order, UserId = userId,
                    OccurredAt = DateTime.UtcNow, EventType = entries.FirstOrDefault().State switch
                    {
                        EntityState.Added => "OrderItemAdded",
                        EntityState.Deleted => "OrderItemsDeleted",
                        _ => "OrderItemsUpdated"
                    },
                    NewValuesJson = JsonSerializer.Serialize(new { OrderItemIds = ids })
                });
                await db.SaveChangesAsync();
            }
            await transaction.CommitAsync();
            return OrderItemError.None;
        }
    }
}
