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
                : SingleCurrencyValue(order.Items, item => item.Currency, item => item.Price * item.Quantity)
        };

        private static decimal? SingleCurrencyValue<T>(IEnumerable<T>? items, Func<T, Enums.Currency> currency, Func<T, decimal> value) =>
            items is not null && items.Select(currency).Distinct().Count() == 1 ? items.Sum(value) : null;

        internal static OrderItemDTO ToItemDTO(OrderItem item) => new(
            item.Id,
            item.Product?.Name,
            item.Product?.Code,
            item.Product?.Status,
            item.Product?.Type?.Name,
            item.Product?.Category?.Name,
            item.Product?.UnitId,
            item.Product?.Unit?.Symbol,
            item.Quantity,
            item.Price,
            item.VatRate,
            item.Currency,
            item.Note);
    }
}
