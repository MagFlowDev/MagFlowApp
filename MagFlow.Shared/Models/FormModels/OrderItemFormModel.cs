using MagFlow.Shared.DTOs.CompanyScope;

namespace MagFlow.Shared.Models.FormModels
{
    public sealed record OrderItemFormModel
    {
        public int Id { get; init; }
        public OrderItemOption? Choice { get; init; }
        public int UnitId { get; set; }
        public decimal? Quantity { get; set; }
        public OrderItemLocation? PlannedLocation { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? SellingPrice { get; set; }
        public decimal? ServiceValue { get; set; }
        public decimal VatRate { get; set; }
        public Enums.Currency Currency { get; set; }
        public DateTime? CompletionDate { get; set; }
        public string? Note { get; set; }
        public Dictionary<int, string> Values { get; init; } = [];

        public static OrderItemFormModel From(OrderItemDTO item) => new()
        {
            Id = item.Id, Choice = item.Choice, UnitId = item.UnitId, Quantity = item.Quantity,
            PlannedLocation = item.PlannedLocation, PurchasePrice = item.PurchasePrice,
            SellingPrice = item.SellingPrice, ServiceValue = item.ServiceValue, VatRate = item.VatRate,
            Currency = item.Currency, CompletionDate = item.CompletionDate, Note = item.Note,
            Values = item.Parameters.ToDictionary(x => x.ParameterId, x => x.Value)
        };

        public OrderItemError Validate(DateTime orderDate, IEnumerable<OrderItemValue> parameters)
        {
            if (Choice is null || UnitId <= 0 || Quantity is not > 0 || !FitsDecimal(Quantity.Value))
                return OrderItemError.InvalidQuantity;
            if (CompletionDate?.Date < orderDate.Date)
                return OrderItemError.InvalidDate;
            if (VatRate is < 0 or > 100 || !Enum.IsDefined(Currency) ||
                new[] { PurchasePrice, SellingPrice, ServiceValue, VatRate }.Any(v => v.HasValue && !FitsDecimal(v.Value)))
                return OrderItemError.InvalidPrice;
            foreach (var parameter in parameters)
            {
                var value = Values.GetValueOrDefault(parameter.ParameterId);
                if (string.IsNullOrWhiteSpace(value))
                    continue;
                if (parameter.Type == Enums.ValueType.Integer && !int.TryParse(value, out _) ||
                    parameter.Type == Enums.ValueType.Decimal && !decimal.TryParse(value, out _))
                    return OrderItemError.InvalidParameter;
            }
            return OrderItemError.None;
        }

        private static bool FitsDecimal(decimal value) =>
            value >= 0 && value < 100000000000000m && decimal.Round(value, 4) == value;
    }

    public enum OrderItemError
    {
        Failed, None, InvalidQuantity, InvalidPrice, InvalidDate, InvalidParameter, Unavailable, InsufficientStock, InUse
    }
}
