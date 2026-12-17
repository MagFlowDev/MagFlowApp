using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Interfaces;

namespace MagFlow.Shared.DTOs.CompanyScope
{
    public class OrderDTO : IBaseDTO, ICodeDTO
    {
        public int Id { get; set; }
        public string Code { get; init; } = string.Empty;
        public string OrderNumber { get; init; } = string.Empty;
        public string? ContractorName { get; init; }
        public string? ContractorTaxNumber { get; init; }
        public string? ContractorPhone { get; init; }
        public Enums.EntityStatus Status { get; init; }
        public string? OrderTypeName { get; init; }
        public OrderKind Kind { get; init; }
        public DateTime OrderDate { get; init; }
        public DateTime? ConfirmedAt { get; init; }
        public string? ClientOrderNumber { get; init; }
        public string? Note { get; init; }
        public int? OriginalOrderId { get; init; }
        public string? OriginalOrderNumber { get; init; }
        public OrderKind OriginalOrderKind { get; init; }
        public string? PlannedWarehouseName { get; init; }
        public DateTime? PlannedCompletionDate { get; init; }
        public DateTime? PlannedReceiptDate { get; init; }
        public DateTime? PlannedMaterialDeliveryDate { get; init; }
        public DateTime? RentalFrom { get; init; }
        public DateTime? RentalTo { get; init; }
        public decimal? Value { get; init; }
        public int ItemsCount { get; init; }
        public IReadOnlyList<OrderItemTotalDTO> ItemTotals { get; init; } = [];
        public DateTime? CreatedAt { get; set; }
        public DateTime? RemovedAt { get; set; }
    }
}
