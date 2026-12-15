using MagFlow.Domain.CompanyScope;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;

namespace MagFlow.BLL.Mappers.Domain.CompanyScope
{
    public static class OrderMapper
    {
        public static OrderDTO ToDTO(Order order) => new()
        {
            Id = order.Id,
            Code = order.Code,
            OrderNumber = order.OrderNumber,
            ContractorName = order.Contractor?.Name,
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
            Value = order.Items is { Count: > 0 } && order.Items.Select(item => item.Currency).Distinct().Count() == 1
                ? order.Items.Sum(item => item.Price * item.Quantity)
                : null
        };
    }
}
