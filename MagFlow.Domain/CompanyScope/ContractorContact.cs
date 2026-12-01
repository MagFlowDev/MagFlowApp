namespace MagFlow.Domain.CompanyScope
{
    public class ContractorContact
    {
        public int Id { get; set; }
        public int ContractorId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? RemovedAt { get; set; }
    }
}
