using FluentValidation;
using MagFlow.Shared.Models.FormModels;
using MagFlow.Shared.Validators.Resources;
using Microsoft.Extensions.Localization;
using System.Net.Mail;

namespace MagFlow.Shared.Validators.Company
{
    public class ContractorContactFormValidator : AbstractValidator<ContractorContactFormModel>
    {
        public ContractorContactFormValidator(IStringLocalizer<Validations> localizer)
        {
            RuleFor(contact => contact.FirstName).NotEmpty().WithMessage(localizer[Validations.FirstNameRequired]);
            RuleFor(contact => contact.LastName).NotEmpty().WithMessage(localizer[Validations.LastNameRequired]);
            RuleFor(contact => contact.Email)
                .Must(value =>
                {
                    var email = value?.Trim();
                    return MailAddress.TryCreate(email, out var address) && address.Address == email;
                })
                .WithMessage(localizer[Validations.InvalidEmail])
                .When(contact => !string.IsNullOrWhiteSpace(contact.Email));
        }
    }
}
