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
        public Enums.EntityStatus Status { get; init; }
        public string? OrderTypeName { get; init; }
        public decimal? Value { get; init; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? RemovedAt { get; set; }
    }
}
