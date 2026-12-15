using FluentValidation;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.FormModels;
using MagFlow.Shared.Validators.Resources;
using Microsoft.Extensions.Localization;

namespace MagFlow.Shared.Validators.Company
{
    public class OrderFormValidator : AbstractValidator<OrderFormModel>
    {
        public OrderFormValidator(IStringLocalizer<Validations> localizer, OrderGeneralInformationValidator informationValidator, OrderPlanValidator planValidator)
        {
            RuleFor(model => model.GeneralInformation)
                .NotNull().WithMessage(localizer[Validations.OrderInformationRequired])
                .SetValidator(informationValidator);
            RuleFor(model => model.Plan).SetValidator(planValidator);
        }
    }

    public class OrderGeneralInformationValidator : AbstractValidator<OrderGeneralInformation>
    {
        public OrderGeneralInformationValidator(IStringLocalizer<Validations> localizer)
        {
            RuleFor(info => info.OrderTypeId).GreaterThan(0).WithMessage(localizer[Validations.TypeRequired]);
            RuleFor(info => info.Kind).IsInEnum().NotEqual(OrderKind.Unknown).WithMessage(localizer[Validations.TypeRequired]);
            RuleFor(info => info.OrderDate).Must(date => date.HasValue && date.Value.Date != DateTime.MinValue)
                .WithMessage(localizer[Validations.OrderDateRequired]);
            RuleFor(info => info.ContractorId).NotNull().GreaterThan(0).WithMessage(localizer[Validations.ContractorRequired])
                .When(info => info.Kind.RequiresClient());
            RuleFor(info => info.OriginalOrderId).NotNull().GreaterThan(0).WithMessage(localizer[Validations.OriginalOrderRequired])
                .When(info => info.Kind == OrderKind.Complaint);
            RuleFor(info => info.RentalFrom).NotEmpty().WithMessage(localizer[Validations.OrderRentalDatesRequired])
                .When(info => info.Kind == OrderKind.Rental);
            RuleFor(info => info.RentalTo).NotEmpty().WithMessage(localizer[Validations.OrderRentalDatesRequired])
                .Must((info, end) => !end.HasValue || !info.RentalFrom.HasValue || end.Value.Date >= info.RentalFrom.Value.Date)
                .WithMessage(localizer[Validations.OrderRentalDatesInvalid])
                .When(info => info.Kind == OrderKind.Rental);
            RuleFor(info => info.CompletionDate).Must((info, completion) =>
                    !completion.HasValue || !info.OrderDate.HasValue || completion.Value.Date >= info.OrderDate.Value.Date)
                .WithMessage(localizer[Validations.OrderPlanDatesInvalid])
                .When(info => info.Kind is OrderKind.Internal or OrderKind.Maintenance);
        }
    }

    public class OrderPlanValidator : AbstractValidator<OrderPlan>
    {
        public OrderPlanValidator(IStringLocalizer<Validations> localizer)
        {
            RuleFor(plan => plan.CompletionDate)
                .Must((plan, completion) => !completion.HasValue || !plan.MaterialDeliveryDate.HasValue ||
                    completion.Value.Date >= plan.MaterialDeliveryDate.Value.Date)
                .WithMessage(localizer[Validations.OrderPlanDatesInvalid]);
        }
    }
}
