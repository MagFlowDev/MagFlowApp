using FluentValidation;
using MagFlow.BLL.Mappers.Domain.CompanyScope;
using MagFlow.BLL.Services.Interfaces;
using MagFlow.DAL.Repositories.CompanyScope.Interfaces;
using MagFlow.Domain.CompanyScope;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.FormModels;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace MagFlow.BLL.Services
{
    public class ContractorService : BaseCompanyService<Contractor, ContractorDTO>, IContractorService
    {
        private readonly IContractorRepository _contractorRepository;

        private readonly INetworkService _networkService;
        private readonly IValidator<ContractorFormModel> _validator;
        private readonly IValidator<ContractorContactFormModel> _contactValidator;

        public ContractorService(IContractorRepository contractorRepository,
            INetworkService networkService,
            IValidator<ContractorFormModel> validator,
            IValidator<ContractorContactFormModel> contactValidator,
            ILogger<ContractorService> logger) : base(contractorRepository, networkService, logger)
        {
            _contractorRepository = contractorRepository;
            _networkService = networkService;
            _validator = validator;
            _contactValidator = contactValidator;
        }

        public async Task<Enums.Result> AddContractor(ContractorFormModel model)
        {
            var userId = _networkService.GetUserId();
            if (!userId.HasValue || model == null || !(await _validator.ValidateAsync(model)).IsValid)
                return Enums.Result.Error;

            return await _contractorRepository.AddAsync(model.ToEntity(userId.Value));
        }

        public async Task<Enums.Result> UpdateGeneralInformation(int id, ContractorFormModel model)
        {
            var userId = _networkService.GetUserId();
            if (id <= 0 || !userId.HasValue || model is null || !(await _validator.ValidateAsync(model)).IsValid)
                return Enums.Result.Error;

            var values = model.ToGeneralInformationValues();
            return await _contractorRepository.UpdateGeneralInformation(id, values, userId.Value);
        }

        public async Task<Enums.Result> ChangeStatuses(IReadOnlyCollection<int> ids, Enums.EntityStatus status)
        {
            if (ids.Count == 0 || ids.Any(id => id <= 0) ||
                status is not (Enums.EntityStatus.Active or Enums.EntityStatus.Inactive))
                return Enums.Result.Error;

            var userId = _networkService.GetUserId();
            if (!userId.HasValue)
                return Enums.Result.Error;

            return await _contractorRepository.ChangeStatuses(ids.Distinct().ToArray(), status, userId.Value);
        }

        public async Task<QueryResponse<ContractorContactDTO>> GetContacts(
            int contractorId, QueryOptions<ContractorContact> options)
        {
            var response = await _contractorRepository.GetContacts(contractorId, options);
            return new QueryResponse<ContractorContactDTO>
            {
                TotalCount = response.TotalCount,
                Elements = response.Elements.Select(contact => new ContractorContactDTO
                {
                    Id = contact.Id,
                    FirstName = contact.FirstName,
                    LastName = contact.LastName,
                    Phone = contact.Phone,
                    Email = contact.Email
                }).ToList()
            };
        }

        public async Task<Enums.Result> SaveContact(int contractorId, int? contactId, ContractorContactFormModel model)
        {
            if (contractorId <= 0 || contactId is <= 0 || model is null ||
                !(await _contactValidator.ValidateAsync(model)).IsValid)
                return Enums.Result.Error;

            var values = new ContractorContactFormModel
            {
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                Phone = string.IsNullOrWhiteSpace(model.Phone) ? null : model.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim()
            };
            return await _contractorRepository.SaveContact(contractorId, contactId, values);
        }

        public async Task<Enums.Result> DeleteContact(int contractorId, int contactId)
        {
            if (contractorId <= 0 || contactId <= 0)
                return Enums.Result.Error;

            return await _contractorRepository.DeleteContact(contractorId, contactId);
        }

        public async Task<Enums.Result> RestoreArchivedContractors(IReadOnlyCollection<int> ids)
        {
            if (ids.Count == 0 || ids.Any(id => id <= 0))
                return Enums.Result.Error;

            return await _contractorRepository.RestoreArchivedContractors(ids.Distinct().ToArray());
        }
    }
}
