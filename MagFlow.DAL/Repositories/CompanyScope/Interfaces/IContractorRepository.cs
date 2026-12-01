using MagFlow.Domain.CompanyScope;
using MagFlow.EF;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.FormModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MagFlow.DAL.Repositories.CompanyScope.Interfaces
{
    public interface IContractorRepository : IRepository<Contractor, CompanyDbContext>
    {
        Task<Enums.Result> UpdateGeneralInformation(int id, ContractorFormGeneralInformation values, Guid userId);
        Task<Enums.Result> ChangeStatuses(IReadOnlyCollection<int> ids, Enums.EntityStatus status, Guid userId);
        Task<Enums.Result> RestoreArchivedContractors(IReadOnlyCollection<int> ids);
        Task<QueryResponse<ContractorContact>> GetContacts(int contractorId, QueryOptions<ContractorContact> options);
        Task<Enums.Result> SaveContact(int contractorId, int? contactId, ContractorContactFormModel values);
        Task<Enums.Result> DeleteContact(int contractorId, int contactId);
    }
}
