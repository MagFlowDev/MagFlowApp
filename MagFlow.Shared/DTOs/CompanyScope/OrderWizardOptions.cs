using MagFlow.Shared.Models;

namespace MagFlow.Shared.DTOs.CompanyScope
{
    public record OrderTypeOption(int Id, OrderKind Kind);
    public record OrderLookupOption(int Id, string Name);
}
