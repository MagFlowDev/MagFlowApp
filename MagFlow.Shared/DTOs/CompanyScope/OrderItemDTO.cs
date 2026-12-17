using MagFlow.Shared.Models;

namespace MagFlow.Shared.DTOs.CompanyScope
{
    public sealed record OrderItemOption(
        int ProductId, string Name, int? ItemId = null, string? Code = null,
        string? Location = null, decimal? Available = null, string? StockUnit = null,
        int? SourceOrderItemId = null, Enums.EntityStatus? Status = null,
        decimal? PurchasePrice = null, decimal? SellingPrice = null,
        decimal? VatRate = null, Enums.Currency? Currency = null, int? StockUnitId = null);

    public sealed record OrderItemLocation(int? WarehouseId, int? SectorId, int? RowId, int? SlotId, string Label)
    {
        public static string Format(params string?[] names) =>
            string.Join(" / ", names.Where(name => !string.IsNullOrWhiteSpace(name)));
    }

    public sealed record OrderItemValue(int ParameterId, string Name, string? Symbol,
        Enums.ValueType Type, bool Required, string Value);

    public sealed class OrderItemDTO
    {
        public int Id { get; init; }
        public OrderItemOption Choice { get; init; } = default!;
        public string? ProductType { get; init; }
        public string? ProductCategory { get; init; }
        public int UnitId { get; init; }
        public string? UnitSymbol { get; init; }
        public decimal Quantity { get; init; }
        public OrderItemLocation? PlannedLocation { get; init; }
        public decimal? PurchasePrice { get; init; }
        public decimal? SellingPrice { get; init; }
        public decimal? ServiceValue { get; init; }
        public decimal VatRate { get; init; }
        public Enums.Currency Currency { get; init; }
        public DateTime? CompletionDate { get; init; }
        public string? Note { get; init; }
        public IReadOnlyList<OrderItemValue> Parameters { get; init; } = [];
    }
}
