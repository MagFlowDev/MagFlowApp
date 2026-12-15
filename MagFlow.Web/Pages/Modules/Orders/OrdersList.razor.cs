using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Enumerators;
using MagFlow.Web.Components.Dialogs;
using MagFlow.Web.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using OrderEntity = MagFlow.Domain.CompanyScope.Order;

namespace MagFlow.Web.Pages.Modules.Orders
{
    public partial class OrdersList
    {
        [Parameter] public bool Archived { get; set; }

        private MudDataGrid<OrderDTO> _ordersDataGrid = default!;
        private IReadOnlyList<OrderTypeOption> ActiveOrderTypes { get; set; } = [];
        private bool _deleting;
        private bool CanDeleteSelection => _ordersDataGrid?.Selection is { Count: > 0 } selected &&
            selected.All(order => order.Status == Enums.EntityStatus.New);

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            if (Archived)
                return;

            try
            {
                ActiveOrderTypes = await OrderService.GetActiveOrderTypes();
            }
            catch
            {
                Snackbar.Add(Localizer[Langs.ErrorOccured], Severity.Error);
            }
        }

        private async Task<GridData<OrderDTO>> ReloadOrders(GridState<OrderDTO> state, CancellationToken token)
        {
            var sort = state.SortDefinitions.FirstOrDefault();
            var sortBy = sort?.SortBy;
            if (Guid.TryParse(sortBy, out _))
                sortBy = _ordersDataGrid.RenderedColumns.FirstOrDefault(column => column.PropertyName == sortBy)?.Tag?.ToString();

            var options = new QueryOptions<OrderEntity>
            {
                PageNumber = state.Page,
                PageSize = state.PageSize,
                SortBy = sortBy ?? nameof(OrderDTO.CreatedAt),
                Descending = sort?.Descending ?? true,
                Includes = query => query.Include(order => order.Contractor).Include(order => order.OrderType).Include(order => order.Items)
            };

            var response = await OrderService.GetManyAsync(options, Archived);
            return new GridData<OrderDTO> { Items = response.Elements, TotalItems = response.TotalCount };
        }

        private void OpenOrderWizard(int typeId)
        {
            if (HasModulePermission("Orders", PermissionFlags.Add) && ActiveOrderTypes.Any(type => type.Id == typeId))
                Navigation.NavigateTo($"/order/add/{typeId}");
        }

        private void OpenOrder(OrderDTO order)
        {
            if (HasModulePermission("Orders", PermissionFlags.Read))
                Navigation.NavigateTo($"/order/{order.Id}");
        }

        private async Task DeleteSelectedOrders()
        {
            if (_deleting || !CanDeleteSelection || !HasModulePermission("Orders", PermissionFlags.Delete))
                return;

            var orders = _ordersDataGrid.Selection.ToList();
            _deleting = true;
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

                var result = await OrderService.DeleteEntities(orders);
                if (result == Enums.Result.Success)
                {
                    _ordersDataGrid.Selection.Clear();
                    await _ordersDataGrid.ReloadServerData();
                    Snackbar.Add(Localizer[Langs.DeleteSuccess], Severity.Success);
                    return;
                }

                Snackbar.Add(Localizer[Langs.DeleteFailed], Severity.Error);
            }
            finally
            {
                _deleting = false;
            }
        }
    }
}
