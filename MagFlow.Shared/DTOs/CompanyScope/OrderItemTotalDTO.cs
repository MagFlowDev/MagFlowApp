using MagFlow.Shared.Models;

namespace MagFlow.Shared.DTOs.CompanyScope
{
    public sealed record OrderItemTotalDTO(
        int UnitId,
        string? UnitSymbol,
        Enums.Currency Currency,
        decimal VatRate,
        int Count,
        decimal Quantity,
        decimal Value,
        bool HasStockItems);
}
