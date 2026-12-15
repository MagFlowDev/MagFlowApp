using MagFlow.Domain.CompanyScope;
using MagFlow.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace MagFlow.EF.Seeds.CompanyScope
{
    public class OrderTypeSeeder : ICompanySeeder
    {
        public int Step => 20;

        public void Seed(CompanyDbContext context, string companyName) =>
            SeedAsync(context, companyName, CancellationToken.None).GetAwaiter().GetResult();

        public async Task SeedAsync(CompanyDbContext context, string companyName, CancellationToken cancellationToken)
        {
            var existing = await context.OrderTypes.Select(type => type.Kind).ToListAsync(cancellationToken);
            var definitions = new[]
            {
                (OrderKind.Purchase, "Zakup"),
                (OrderKind.Sale, "Sprzedaż"),
                (OrderKind.Service, "Usługa"),
                (OrderKind.Mixed, "Mieszane"),
                (OrderKind.Internal, "Wewnętrzne"),
                (OrderKind.Maintenance, "Serwis"),
                (OrderKind.Rental, "Wynajem"),
                (OrderKind.Complaint, "Reklamacja")
            };
            var missing = definitions.Where(definition => !existing.Contains(definition.Item1)).Select(definition => new OrderType
            {
                Kind = definition.Item1,
                Name = definition.Item2,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }).ToArray();

            if (missing.Length > 0)
            {
                context.OrderTypes.AddRange(missing);
                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
