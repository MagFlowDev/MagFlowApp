namespace MagFlow.Shared.Models.FormModels
{
    public class OrderFormModel
    {
        public OrderGeneralInformation GeneralInformation { get; set; } = new();
    }

    public class OrderGeneralInformation
    {
        public string OrderNumber { get; set; } = string.Empty;
        public int ContractorId { get; set; }
        public int OrderTypeId { get; set; }
        public DateTime? OrderDate { get; set; }
        public string? ClientOrderNumber { get; set; }
        public string? Note { get; set; }
    }
}
