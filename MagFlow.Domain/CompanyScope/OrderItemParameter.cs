namespace MagFlow.Domain.CompanyScope
{
    public class OrderItemParameter
    {
        public int OrderItemId { get; set; }
        public int ParameterId { get; set; }
        public CustomParameter? Parameter { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
