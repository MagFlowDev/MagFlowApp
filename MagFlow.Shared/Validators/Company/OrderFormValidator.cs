using FluentValidation;
using MagFlow.Shared.Models.FormModels;
using MagFlow.Shared.Validators.Resources;
using Microsoft.Extensions.Localization;

namespace MagFlow.Shared.Validators.Company
{
    public class OrderFormValidator : AbstractValidator<OrderFormModel>
    {
        public OrderFormValidator(IStringLocalizer<Validations> localizer, OrderGeneralInformationValidator informationValidator)
        {
            RuleFor(model => model.GeneralInformation)
                .NotNull().WithMessage(localizer[Validations.OrderInformationRequired])
                .SetValidator(informationValidator);
        }
    }

    public class OrderGeneralInformationValidator : AbstractValidator<OrderGeneralInformation>
    {
        public OrderGeneralInformationValidator(IStringLocalizer<Validations> localizer)
        {
            RuleFor(info => info.OrderNumber)
                .NotEmpty().WithMessage(localizer[Validations.OrderNumberRequired]);
            RuleFor(info => info.ContractorId)
                .GreaterThan(0).WithMessage(localizer[Validations.ContractorRequired]);
            RuleFor(info => info.OrderTypeId)
                .GreaterThan(0).WithMessage(localizer[Validations.TypeRequired]);
            RuleFor(info => info.OrderDate)
                .Must(date => date.HasValue && date.Value.Date != DateTime.MinValue)
                .WithMessage(localizer[Validations.OrderDateRequired]);
        }
    }
}
