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
        private IReadOnlyList<OrderItemTotalDTO> _itemTotals = [];
        private string? _loadedOrderId;
        private int _loadVersion;
        private IReadOnlyList<OrderProgressStep> _progress = [];
        private bool _loadingOrder;

        private SectionsEnums.OrderDetailsSection _currentSection = SectionsEnums.OrderDetailsSection.GeneralInformation;
        private bool _isMenuOpened = false;

        private bool _loadingDelete;

        protected override async Task OnParametersSetAsync()
        {
            if (_loadedOrderId == OrderId)
                return;

            _loadedOrderId = OrderId;
            _currentSection = SectionsEnums.OrderDetailsSection.GeneralInformation;
            await LoadOrder();
        }

        private async Task LoadOrder()
        {
            var loadVersion = ++_loadVersion;
            _loadingOrder = true;
            _order = null;
            _progress = [];

            try
            {
                if (!int.TryParse(OrderId, out var id) || id <= 0)
                    return;

                var order = await OrderService.GetEntityAsync(id);
                if (_loadVersion != loadVersion || order is null)
                    return;

                _order = order;
                _itemTotals = order.ItemTotals;
                _progress = OrderProgressDefinition.Build(order, Localizer);
            }
            finally
            {
                if (_loadVersion == loadVersion)
                    _loadingOrder = false;
            }
        }

        private void OnSectionChanged(SectionsEnums.OrderDetailsSection section)
        {
            if (_currentSection == section)
                return;
            _currentSection = section;
            StateHasChanged();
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
