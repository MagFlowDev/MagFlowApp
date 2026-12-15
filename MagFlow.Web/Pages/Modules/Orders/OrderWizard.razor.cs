using MagFlow.BLL.Services.Interfaces;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Enumerators;
using MagFlow.Shared.Models.FormModels;
using MagFlow.Web.Components.Wizards;
using MagFlow.Web.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MudBlazor;

namespace MagFlow.Web.Pages.Modules.Orders
{
    public partial class OrderWizard : StepperWizardBase<OrderFormModel>
    {
        [Parameter] public int OrderTypeId { get; set; }
        [Inject] private IOrderService OrderService { get; set; } = default!;
        [Inject] private ILocalCacheService Cache { get; set; } = default!;
        [Inject] private IServiceProvider ServiceProvider { get; set; } = default!;
        [Inject] private IJSRuntime JsRuntime { get; set; } = default!;
        [Inject] private ISnackbar Notifications { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;

        private OrderTypeOption? _orderType;
        private OrderLookupOption? _originalOrder;
        private IReadOnlyList<OrderLookupOption> _contractors = [];
        private IReadOnlyList<OrderLookupOption> _warehouses = [];
        private int? _loadedTypeId;
        private bool _typeUnavailable;

        private OrderKind Kind => _orderType?.Kind ?? OrderKind.Unknown;
        private bool HasPlanStep => Kind.HasPlan();
        private string WizardTitle => Kind switch
        {
            OrderKind.Purchase => Langs.AddPurchaseOrder,
            OrderKind.Sale => Langs.AddSalesOrder,
            OrderKind.Service => Langs.AddServiceOrder,
            OrderKind.Mixed => Langs.AddMixedOrder,
            OrderKind.Internal => Langs.AddInternalOrder,
            OrderKind.Maintenance => Langs.AddMaintenanceOrder,
            OrderKind.Rental => Langs.AddRentalOrder,
            OrderKind.Complaint => Langs.AddComplaintOrder,
            _ => Langs.AddOrder
        };
        private string NoteLabel => Kind switch
        {
            OrderKind.Internal => Langs.OrderPurpose,
            OrderKind.Maintenance => Langs.OrderMaintenanceScope,
            _ => Langs.OrderNotes
        };

        protected override async Task OnInitializedAsync()
        {
            SetServices(Cache, ServiceProvider, JsRuntime, Notifications, Navigation);
            await base.OnInitializedAsync();
            _stepSections[0] = () => _model.GeneralInformation;
            _stepSections[1] = () => _model.Plan;
        }

        protected override async Task OnParametersSetAsync()
        {
            if (_loadedTypeId == OrderTypeId)
                return;

            var typeId = OrderTypeId;
            _loadedTypeId = typeId;
            _orderType = null;
            _typeUnavailable = false;

            try
            {
                var types = await OrderService.GetActiveOrderTypes();
                var type = types.FirstOrDefault(x => x.Id == typeId);
                if (type is null)
                {
                    _typeUnavailable = _loadedTypeId == typeId;
                    return;
                }

                var contractors = type.Kind.RequiresClient() ? await OrderService.GetOrderContractors() : [];
                var warehouses = type.Kind.HasPlannedWarehouse() ? await OrderService.GetOrderWarehouses() : [];
                if (_loadedTypeId != typeId)
                    return;

                _orderType = type;
                _contractors = contractors;
                _warehouses = warehouses;
                _originalOrder = null;
                _step = 0;
                _model = CreateModel();
                _context = new EditContext(_model);
                _messageStore = new ValidationMessageStore(_context);
            }
            catch
            {
                if (_loadedTypeId == typeId)
                {
                    _typeUnavailable = true;
                    Snackbar.Add(Localizer[Langs.ErrorOccured], Severity.Error);
                }
            }
        }

        protected override OrderFormModel CreateModel() => new()
        {
            GeneralInformation = new OrderGeneralInformation
            {
                OrderTypeId = _orderType?.Id ?? OrderTypeId,
                Kind = Kind,
                OrderDate = DateTime.Today
            }
        };

        protected override Task ResetForm(MudStepper stepper)
        {
            if (_isBusy)
                return Task.CompletedTask;

            _originalOrder = null;
            _step = 0;
            return base.ResetForm(stepper);
        }

        private async Task<IEnumerable<OrderLookupOption>> SearchOriginalOrders(string? search, CancellationToken token) =>
            await OrderService.SearchOriginalOrders(search, token);

        private void SetOriginalOrder(OrderLookupOption? order)
        {
            _originalOrder = order;
            _model.GeneralInformation.OriginalOrderId = order?.Id;
            _context.NotifyFieldChanged(new FieldIdentifier(
                _model.GeneralInformation, nameof(OrderGeneralInformation.OriginalOrderId)));
        }

        protected override async Task Save()
        {
            if (_isBusy || _orderType is null || !HasModulePermission("Orders", PermissionFlags.Add))
                return;

            _isBusy = _loading = true;
            try
            {
                if (!await ValidateStep(0) || (HasPlanStep && !await ValidateStep(1)))
                    return;

                var result = await OrderService.AddOrder(_model);
                if (result.Result == Enums.Result.Success && result.OrderId is int orderId)
                {
                    Snackbar.Add(Localizer[Langs.ActionSucceed], Severity.Success);
                    NavigationManager.NavigateTo($"/order/{orderId}");
                    return;
                }

                Snackbar.Add(Localizer[Langs.ErrorOccured], Severity.Error);
            }
            catch
            {
                Snackbar.Add(Localizer[Langs.ErrorOccured], Severity.Error);
            }
            finally
            {
                _isBusy = _loading = false;
            }
        }
    }
}
