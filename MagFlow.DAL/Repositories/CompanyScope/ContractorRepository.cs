using MagFlow.DAL.Repositories.CompanyScope.Interfaces;
using MagFlow.Domain.CompanyScope;
using MagFlow.DAL.Helpers;
using MagFlow.EF;
using MagFlow.Shared.Constants;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Domain.CompanyScope;
using MagFlow.Shared.Models.FormModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MagFlow.DAL.Repositories.CompanyScope
{
    public class ContractorRepository : BaseCompanyRepository<Contractor, ContractorRepository>, IContractorRepository
    {
        public ContractorRepository(ICoreDbContextFactory coreContextFactory, 
            ICompanyDbContextFactory companyContextFactory, 
            ILogger<ContractorRepository> logger) : base(coreContextFactory, companyContextFactory, logger)
        {
        }

        public async Task<QueryResponse<ContractorContact>> GetContacts(
            int contractorId, QueryOptions<ContractorContact> options)
        {
            try
            {
                await using var context = _companyContextFactory.CreateDbContext();
                var contacts = context.ContractorContacts.AsNoTracking()
                    .Where(contact => contact.ContractorId == contractorId && contact.RemovedAt == null)
                    .ApplyColumnFilters(options.ColumnFilters);

                return new QueryResponse<ContractorContact>
                {
                    TotalCount = await contacts.CountAsync(),
                    Elements = await contacts
                        .ApplySorting(options.SortBy ?? nameof(ContractorContact.Id), options.Descending)
                        .Paginate(options.PageNumber, options.PageSize)
                        .ToListAsync()
                };
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to read contacts for contractor {ContractorId}", contractorId);
                return new QueryResponse<ContractorContact>();
            }
        }

        public async Task<Enums.Result> SaveContact(int contractorId, int? contactId, ContractorContactFormModel values)
        {
            try
            {
                await using var context = _companyContextFactory.CreateDbContext();
                await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                if (!await CanChangeContacts(context, contractorId))
                    return Enums.Result.Error;

                ContractorContact contact;
                if (contactId.HasValue)
                {
                    var existing = await FindContact(context, contractorId, contactId.Value);
                    if (existing is null)
                        return Enums.Result.Error;

                    contact = existing;
                }
                else
                {
                    contact = new ContractorContact { ContractorId = contractorId };
                    context.ContractorContacts.Add(contact);
                }

                contact.FirstName = values.FirstName;
                contact.LastName = values.LastName;
                contact.Phone = values.Phone;
                contact.Email = values.Email;
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Enums.Result.Success;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to save contact for contractor {ContractorId}", contractorId);
                return Enums.Result.Error;
            }
        }

        public async Task<Enums.Result> DeleteContact(int contractorId, int contactId)
        {
            try
            {
                await using var context = _companyContextFactory.CreateDbContext();
                await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
                if (!await CanChangeContacts(context, contractorId))
                    return Enums.Result.Error;

                var contact = await FindContact(context, contractorId, contactId);
                if (contact is null)
                    return Enums.Result.Error;

                contact.RemovedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Enums.Result.Success;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to delete contact for contractor {ContractorId}", contractorId);
                return Enums.Result.Error;
            }
        }

        private static Task<bool> CanChangeContacts(CompanyDbContext context, int contractorId) =>
            context.Contractors.AnyAsync(contractor => contractor.Id == contractorId &&
                contractor.RemovedAt == null && contractor.Status != Enums.EntityStatus.Deleted);

        private static Task<ContractorContact?> FindContact(CompanyDbContext context, int contractorId, int contactId) =>
            context.ContractorContacts.AsTracking().SingleOrDefaultAsync(contact =>
                contact.ContractorId == contractorId && contact.Id == contactId && contact.RemovedAt == null);

        public async Task<Enums.Result> UpdateGeneralInformation(int id, ContractorFormGeneralInformation values, Guid userId)
        {
            try
            {
                await using var context = _companyContextFactory.CreateDbContext();
                await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

                var contractor = await context.Contractors.AsTracking().SingleOrDefaultAsync(
                    contractor => contractor.Id == id && contractor.RemovedAt == null &&
                                  contractor.Status != Enums.EntityStatus.Deleted);

                if (contractor is null)
                    return Enums.Result.Error;

                var entry = context.Entry(contractor);
                entry.CurrentValues.SetValues(new
                {
                    values.Name,
                    values.TaxNumber,
                    values.ContactPhone,
                    values.ContactEmail,
                    values.Address,
                    values.PostalCode,
                    values.City,
                    values.Country
                });
                var changes = entry.Properties.Where(property => property.IsModified).ToArray();

                if (changes.Length > 0)
                {
                    context.EntitiesHistory.Add(new EntityHistory
                    {
                        EntityId = contractor.Id,
                        EntityType = contractor.EntityType,
                        EventType = HistoryEventTypes.ENTITY_UPDATED,
                        OccurredAt = DateTime.UtcNow,
                        UserId = userId,
                        OldValuesJson = JsonSerializer.Serialize(
                            changes.ToDictionary(property => property.Metadata.Name, property => property.OriginalValue)),
                        NewValuesJson = JsonSerializer.Serialize(
                            changes.ToDictionary(property => property.Metadata.Name, property => property.CurrentValue))
                    });
                    await context.SaveChangesAsync();
                }

                await transaction.CommitAsync();
                return Enums.Result.Success;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to update contractor {ContractorId}", id);
                return Enums.Result.Error;
            }
        }

        public async Task<Enums.Result> ChangeStatuses(IReadOnlyCollection<int> ids, Enums.EntityStatus status, Guid userId)
        {
            try
            {
                await using var context = _companyContextFactory.CreateDbContext();
                await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

                var contractors = await context.Contractors
                    .AsTracking()
                    .Where(contractor => ids.Contains(contractor.Id) && contractor.RemovedAt == null)
                    .ToListAsync();

                if (contractors.Count != ids.Count ||
                    contractors.Any(contractor => contractor.Status == Enums.EntityStatus.Deleted))
                    return Enums.Result.Error;

                var occurredAt = DateTime.UtcNow;
                foreach (var contractor in contractors.Where(contractor => contractor.Status != status))
                {
                    var previousStatus = contractor.Status;
                    contractor.ChangeStatus(status);

                    context.EntitiesHistory.Add(new EntityHistory
                    {
                        EntityId = contractor.Id,
                        EntityType = contractor.EntityType,
                        EventType = HistoryEventTypes.ENTITY_UPDATED,
                        OccurredAt = occurredAt,
                        UserId = userId,
                        OldValuesJson = JsonSerializer.Serialize(new { Status = previousStatus }),
                        NewValuesJson = JsonSerializer.Serialize(new { Status = status })
                    });
                }

                await context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Enums.Result.Success;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to change contractor statuses to {Status}", status);
                return Enums.Result.Error;
            }
        }

        public async Task<Enums.Result> RestoreArchivedContractors(IReadOnlyCollection<int> ids)
        {
            try
            {
                await using var context = _companyContextFactory.CreateDbContext();
                await using var transaction = await context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

                var contractors = await context.Contractors
                    .AsTracking()
                    .Where(contractor => ids.Contains(contractor.Id) && contractor.RemovedAt != null)
                    .ToListAsync();

                if (contractors.Count != ids.Count)
                    return Enums.Result.Error;

                foreach (var contractor in contractors)
                {
                    contractor.RemovedAt = null;
                    contractor.ChangeStatus(Enums.EntityStatus.Active);
                }

                await context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Enums.Result.Success;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to restore archived contractors");
                return Enums.Result.Error;
            }
        }
    }
}
