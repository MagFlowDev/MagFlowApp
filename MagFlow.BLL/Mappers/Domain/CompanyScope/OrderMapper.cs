using MagFlow.Domain.CompanyScope;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;

namespace MagFlow.BLL.Mappers.Domain.CompanyScope
{
    public static class OrderMapper
    {
        public static OrderDTO ToDTO(Order order, IReadOnlyList<OrderItemTotalDTO>? itemTotals = null) => new()
        {
            Id = order.Id,
            Code = order.Code,
            OrderNumber = order.OrderNumber,
            ContractorName = order.Contractor?.Name,
            ContractorTaxNumber = itemTotals is not null ? order.Contractor?.TaxNumber : null,
            ContractorPhone = itemTotals is not null ? order.Contractor?.ContactPhone : null,
            OrderTypeName = order.OrderType?.Name,
            Kind = order.OrderType?.Kind ?? OrderKind.Unknown,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            RemovedAt = order.RemovedAt,
            OrderDate = order.OrderDate,
            ConfirmedAt = order.ConfirmedAt,
            ClientOrderNumber = order.ClientOrderNumber,
            Note = order.Note,
            OriginalOrderId = order.OriginalOrderId,
            OriginalOrderNumber = order.OriginalOrder?.OrderNumber,
            OriginalOrderKind = order.OriginalOrder?.OrderType?.Kind ?? OrderKind.Unknown,
            PlannedWarehouseName = order.PlannedWarehouse?.Name,
            PlannedCompletionDate = order.PlannedCompletionDate,
            PlannedReceiptDate = order.PlannedReceiptDate,
            PlannedMaterialDeliveryDate = order.PlannedMaterialDeliveryDate,
            RentalFrom = order.RentalFrom,
            RentalTo = order.RentalTo,
            ItemsCount = itemTotals?.Sum(group => group.Count) ?? order.Items?.Count ?? 0,
            ItemTotals = itemTotals ?? [],
            Value = itemTotals is not null
                ? SingleCurrencyValue(itemTotals, group => group.Currency, group => group.Value)
                : SingleCurrencyValue(order.Items, item => item.Currency, item => item.Price * item.Quantity + (item.ServiceValue ?? 0m))
        };

        private static decimal? SingleCurrencyValue<T>(IEnumerable<T>? items, Func<T, Enums.Currency> currency, Func<T, decimal> value) =>
            items is not null && items.Select(currency).Distinct().Count() == 1 ? items.Sum(value) : null;

        internal static OrderItemDTO ToItemDTO(OrderItem item)
        {
            var product = item.Product!;
            var stock = item.Item;
            var unit = item.Unit ?? product.Unit;
            var planned = item.WarehouseId.HasValue
                ? new OrderItemLocation(item.WarehouseId, item.SectorId, item.RowId, item.SlotId,
                    OrderItemLocation.Format(item.Warehouse?.Name, item.Sector?.Name, item.Row?.Name, item.Slot?.Name))
                : null;
            var values = item.Parameters.ToDictionary(x => x.ParameterId, x => x.Value);
            var kind = item.Order?.OrderType?.Kind;
            return new OrderItemDTO
            {
                Id = item.Id,
                Choice = new OrderItemOption(product.Id, product.Name, stock?.Id, stock?.Code,
                    stock is null ? planned?.Label : stock.Location ?? OrderItemLocation.Format(
                        stock.Warehouse?.Name, stock.Sector?.Name, stock.Row?.Name, stock.Slot?.Name),
                    SourceOrderItemId: item.SourceOrderItemId, Status: stock?.Status ?? product.Status),
                ProductType = product.Type?.Name,
                ProductCategory = product.Category?.Name,
                UnitId = unit?.Id ?? product.UnitId,
                UnitSymbol = unit?.Symbol,
                Quantity = item.Quantity,
                PlannedLocation = planned,
                PurchasePrice = item.PurchasePrice,
                SellingPrice = item.SellingPrice,
                // Older service lines stored a unit price. New lines keep an unset service value distinct from zero.
                ServiceValue = item.ServiceValue ?? (item.Price != 0m && kind is (OrderKind.Service or OrderKind.Maintenance)
                    ? item.Price * item.Quantity : null),
                VatRate = item.VatRate,
                Currency = item.Currency,
                CompletionDate = item.CompletionDate,
                Note = item.Note,
                Parameters = product.Parameters.Where(p => p.Parameter is { RemovedAt: null })
                    .OrderBy(p => p.Id)
                    .Select(p => new OrderItemValue(p.ParameterId, p.Parameter!.Name, p.Parameter.Unit?.Symbol,
                        p.Parameter.ValueType, p.IsRequired, values.GetValueOrDefault(p.ParameterId, string.Empty))).ToArray()
            };
        }
    }
}
