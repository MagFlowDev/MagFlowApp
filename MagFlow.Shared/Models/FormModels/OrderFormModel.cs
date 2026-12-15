namespace MagFlow.Shared.Models.FormModels
{
    public class OrderFormModel
    {
        public OrderGeneralInformation GeneralInformation { get; set; } = new();
        public OrderPlan Plan { get; set; } = new();
    }

    public class OrderGeneralInformation
    {
        public int OrderTypeId { get; set; }
        public OrderKind Kind { get; set; }
        public int? ContractorId { get; set; }
        public int? OriginalOrderId { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? ClientOrderNumber { get; set; }
        public string? Note { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int? PlannedWarehouseId { get; set; }
        public DateTime? RentalFrom { get; set; }
        public DateTime? RentalTo { get; set; }
    }

    public class OrderPlan
    {
        public DateTime? CompletionDate { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public DateTime? MaterialDeliveryDate { get; set; }
        public int? WarehouseId { get; set; }
    }
}
