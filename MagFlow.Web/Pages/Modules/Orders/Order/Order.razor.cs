using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Enumerators;
using MagFlow.Web.Components.Dialogs;
using MagFlow.Web.Resources;
using MudBlazor;

namespace MagFlow.Web.Pages.Modules.Orders.Order
{
    public partial class Order : AuthComponentBase
    {
        private OrderDTO? _order;
        private string? _loadedOrderId;

        private SectionsEnums.OrderDetailsSection _currentSection = SectionsEnums.OrderDetailsSection.GeneralInformation;
        private bool _isMenuOpened = false;

        bool _loadingChangeStatus = false;
        bool _loadingDelete = false;
        bool _loadingSave = false;
        bool _isBusy = false;

        protected override async Task OnParametersSetAsync()
        {
            if (_loadedOrderId == OrderId)
                return;

            var requestedId = OrderId;
            _loadedOrderId = requestedId;
            _order = null;
            if (int.TryParse(requestedId, out var id))
            {
                var order = await OrderService.GetEntityAsync(id);
                if (_loadedOrderId == requestedId)
                    _order = order;
            }
        }

        private void OnSectionChanged(SectionsEnums.OrderDetailsSection section)
        {
            if (_currentSection == section)
                return;
            _currentSection = section;
            StateHasChanged();
        }

        private static IEnumerable<(string Label, string Value)> SummaryFields(OrderDTO order)
        {
            if (!string.IsNullOrWhiteSpace(order.ClientOrderNumber))
                yield return (Langs.OrderClientReference, order.ClientOrderNumber);
            if (order.PlannedCompletionDate is DateTime completion)
                yield return (order.Kind == OrderKind.Sale ? Langs.OrderPlannedIssueDate : Langs.OrderDueDate, completion.ToShortDateString());
            if (order.PlannedReceiptDate is DateTime receipt)
                yield return (Langs.OrderPlannedReceiptDate, receipt.ToShortDateString());
            if (order.PlannedMaterialDeliveryDate is DateTime material)
                yield return (Langs.OrderPlannedMaterialDeliveryDate, material.ToShortDateString());
            if (!string.IsNullOrWhiteSpace(order.PlannedWarehouseName))
                yield return (Langs.OrderTargetWarehouse, order.PlannedWarehouseName);
            if (order.RentalFrom is DateTime from)
                yield return (Langs.OrderRentalFrom, from.ToShortDateString());
            if (order.RentalTo is DateTime to)
                yield return (Langs.OrderRentalTo, to.ToShortDateString());
            if (!string.IsNullOrWhiteSpace(order.Note))
                yield return (order.Kind switch
                {
                    OrderKind.Internal => Langs.OrderPurpose,
                    OrderKind.Maintenance => Langs.OrderMaintenanceScope,
                    _ => Langs.OrderNotes
                }, order.Note);
        }

        private async Task DeleteOrder()
        {
            if (_loadingDelete || _order is not { Status: Enums.EntityStatus.New } order ||
                !HasModulePermission("Orders", PermissionFlags.Delete))
                return;

            _loadingDelete = true;
            try
            {
                var parameters = new DialogParameters<ConfirmDeleteDialog>
                {
                    { dialog => dialog.ContentText, Localizer[Langs.ArchiveOrdersPrompt].Value }
                };
                var dialog = await DialogService.ShowAsync<ConfirmDeleteDialog>(Localizer[Langs.Delete], parameters);
                var confirmation = await dialog.Result;
                if (confirmation is null || confirmation.Canceled)
                    return;

                if (await OrderService.DeleteEntity(order) == Enums.Result.Success)
                {
                    Snackbar.Add(Localizer[Langs.DeleteSuccess], Severity.Success);
                    NavigationManager.NavigateTo("/");
                    return;
                }

                Snackbar.Add(Localizer[Langs.DeleteFailed], Severity.Error);
            }
            finally
            {
                _loadingDelete = false;
            }
        }
    }
}
