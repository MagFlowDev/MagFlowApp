using System.ComponentModel.DataAnnotations;
using MagFlow.BLL.Helpers;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Web.Resources;
using Microsoft.Extensions.Localization;

namespace MagFlow.Web.Pages.Modules.Orders.Order
{
    public sealed record OrderProgressStep(string Label, OrderStepState State);

    public enum OrderStepState
    {
        Upcoming,
        Current,
        Completed,
        Skipped
    }

    internal static class OrderProgressDefinition
    {
        public static IReadOnlyList<OrderProgressStep> Build(OrderDTO order, IStringLocalizer<Langs> localizer)
        {
            if (order.RemovedAt.HasValue || order.Status == Enums.EntityStatus.Deleted)
                return [];

            Stage[] stages = order.Kind switch
            {
                OrderKind.Purchase => [Stage.New, Stage.Confirmed, Stage.ToReceive, Stage.Fulfilled],
                OrderKind.Sale => [Stage.New, Stage.Confirmed, Stage.Picking, Stage.ToIssue, Stage.Fulfilled],
                OrderKind.Service => [Stage.New, Stage.Confirmed, Stage.Waiting, Stage.Processing, Stage.ToIssue, Stage.Fulfilled],
                OrderKind.Mixed => [Stage.New, Stage.Confirmed, Stage.Processing, Stage.ToIssue, Stage.Fulfilled],
                OrderKind.Internal => [Stage.New, Stage.Confirmed, Stage.Processing, Stage.Fulfilled],
                OrderKind.Maintenance => [Stage.New, Stage.Confirmed, Stage.Waiting, Stage.Diagnosis, Stage.Servicing, Stage.ToIssue, Stage.Fulfilled],
                OrderKind.Rental => [Stage.New, Stage.Confirmed, Stage.ToIssue, Stage.Rented, Stage.Returned, Stage.Fulfilled],
                _ => []
            };

            Stage? currentStage = order.Status == Enums.EntityStatus.New ? Stage.New : null;
            return stages.Select(stage => new OrderProgressStep(
                stage.GetDisplayName(localizer),
                stage == currentStage ? OrderStepState.Current : OrderStepState.Upcoming)).ToArray();
        }

        private enum Stage
        {
            [Display(Name = nameof(Langs.OrderStatusNew))] New,
            [Display(Name = nameof(Langs.OrderStatusConfirmed))] Confirmed,
            [Display(Name = nameof(Langs.OrderStatusToReceive))] ToReceive,
            [Display(Name = nameof(Langs.OrderStatusPicking))] Picking,
            [Display(Name = nameof(Langs.OrderStatusWaiting))] Waiting,
            [Display(Name = nameof(Langs.OrderStatusProcessing))] Processing,
            [Display(Name = nameof(Langs.OrderStatusDiagnosis))] Diagnosis,
            [Display(Name = nameof(Langs.OrderStatusServicing))] Servicing,
            [Display(Name = nameof(Langs.OrderStatusToIssue))] ToIssue,
            [Display(Name = nameof(Langs.OrderStatusRented))] Rented,
            [Display(Name = nameof(Langs.OrderStatusReturned))] Returned,
            [Display(Name = nameof(Langs.OrderStatusFulfilled))] Fulfilled
        }
    }
}
