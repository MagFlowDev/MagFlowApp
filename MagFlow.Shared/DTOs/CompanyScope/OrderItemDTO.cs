using MagFlow.Shared.Models;

namespace MagFlow.Shared.DTOs.CompanyScope
{
    public sealed record OrderItemDTO(
        int Id,
        string? ProductName,
        string? ProductCode,
        Enums.EntityStatus? ProductStatus,
        string? ProductType,
        string? ProductCategory,
        int? UnitId,
        string? UnitSymbol,
        decimal Quantity,
        decimal UnitPrice,
        decimal VatRate,
        Enums.Currency Currency,
        string? Note)
    {
        public decimal Value => Quantity * UnitPrice;
    }
}
