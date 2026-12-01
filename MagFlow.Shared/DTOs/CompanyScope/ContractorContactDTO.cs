using MagFlow.Shared.Models.Interfaces;

namespace MagFlow.Shared.DTOs.CompanyScope
{
    public class ContractorContactDTO : IBaseDTO
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
    }
}
