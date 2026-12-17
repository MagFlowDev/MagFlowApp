using MagFlow.BLL.Helpers;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Enumerators;
using MagFlow.Shared.Models.FormModels;
using MagFlow.Web.Components.Dialogs;
using MagFlow.Web.Resources;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace MagFlow.Web.Pages.Modules.Orders.Order;

public partial class OrderItemsGrid
{
    [Parameter, EditorRequired] public OrderDTO Order { get; set; } = default!;
    [Parameter, EditorRequired] public IReadOnlyList<OrderItemTotalDTO> ItemTotals { get; set; } = [];
    [Parameter] public EventCallback<IReadOnlyList<OrderItemTotalDTO>> TotalsChanged { get; set; }

    private readonly HashSet<int> _selected = [];
    private readonly HashSet<int> _loaded = [];
    private readonly Dictionary<int, OrderItemEdit> _edits = [];
    private bool _expandAll = true;
    private int _revision;
    private int? _savingId;
    private OrderItemDTO? _draftRow;
    private OrderItemEdit _draft = new(new());
    private OrderItemFormModel _form => _draft.Model;
    private ProductDTO? _product;
    private IReadOnlyList<OrderItemValue> _fields = [];
    private bool _fromStock;
    private bool _busy;

    private int ItemCount => ItemTotals.Sum(t => t.Count);
    private bool Editing => _draftRow != null;
    private bool IsNew => Order.Status == Enums.EntityStatus.New && Order.RemovedAt == null && Order.ConfirmedAt == null;
    private bool CanEdit => IsNew && HasModulePermission("Orders", PermissionFlags.Edit);
    private bool CanModifySelection => CanEdit && !Editing && !_busy && _selected.Count > 0;
    private bool UsesStock => Order.Kind.RequiresStockItem() || Order.Kind == OrderKind.Internal && _fromStock;
    private bool ShowCode => UsesStock || ItemTotals.Any(t => t.HasStockItems) || _form.Choice?.ItemId != null ||
        Order.Kind == OrderKind.Complaint && Order.OriginalOrderKind.RequiresStockItem();
    private string PickerLabel => Order.Kind == OrderKind.Complaint ? Localizer[Langs.OrderItemSelectSource] :
        UsesStock ? Localizer[Langs.OrderItemSelectStock] : Localizer[Langs.OrderItemSelectProduct];
    private bool? SelectedState => _selected.Count == 0 ? false : _selected.SetEquals(_loaded) ? true : null;

    private IEnumerable<UnitDTO> Units => _product?.Unit is { } unit
        ? unit.RelatedUnits.Where(u => u.ParentUnitConversionRate > 0).Prepend(unit) : [];
    private OrderItemOption? Choice(OrderItemDTO item) => item.Id == 0 ? _form.Choice : item.Choice;
    private IReadOnlyList<OrderItemValue> ParametersFor(OrderItemDTO item) => item.Id == 0 ? _fields : item.Parameters;
    private string Money(OrderItemDTO item, decimal? amount) => amount.HasValue
        ? $"{amount.Value:#,##0.00##} {(EditFor(item).Model.Currency).GetDisplayName(Localizer)}" : "—";

    private static string OptionDetails(OrderItemOption choice) => string.Join(" · ", new[]
    {
        choice.SourceOrderItemId is int id ? $"#{id}" : null, choice.Code, choice.Location,
        $"{choice.Available:0.####} {choice.StockUnit}"
    }.Where(value => !string.IsNullOrWhiteSpace(value)));

    private void ToggleAllParameters() => _expandAll = !_expandAll;

    private OrderItemEdit EditFor(OrderItemDTO item)
    {
        if (item.Id == 0)
            return _draft;
        if (!_edits.TryGetValue(item.Id, out var edit))
            _edits[item.Id] = edit = new OrderItemEdit(OrderItemFormModel.From(item));
        return edit;
    }

    private bool HasChanges(OrderItemDTO item) => CanEdit && EditFor(item).HasChanges;

    private async Task RefreshTotals()
    {
        try
        {
            var totals = await OrderService.GetOrderItemTotals(Order.Id);
            if (!_lifetime.IsCancellationRequested)
                await TotalsChanged.InvokeAsync(totals);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to refresh totals for order {OrderId}", Order.Id);
            Snackbar.Add(Localizer[Langs.CouldNotLoadData], Severity.Error);
        }
    }

    private void ToggleLoaded(bool? value)
    {
        _selected.Clear();
        if (value == true)
            _selected.UnionWith(_loaded);
    }

    private void Toggle(int id, bool value)
    {
        if (value)
            _selected.Add(id);
        else
            _selected.Remove(id);
    }

    private void ToggleDraft()
    {
        if (!CanEdit || _busy)
            return;
        if (Editing)
        {
            CancelDraft();
            return;
        }
        _draftRow = new OrderItemDTO();
        ChangeSource(false);
    }

    private void CancelDraft()
    {
        _draftRow = null;
        ChangeSource(false);
    }

    private void ChangeSource(bool fromStock)
    {
        _fromStock = fromStock;
        _draft = new OrderItemEdit(new());
        _product = null;
        _fields = [];
    }

    private async Task<IEnumerable<OrderItemOption>> Search(string? search, CancellationToken token)
    {
        if (!CanEdit || !Editing)
            return [];
        try
        {
            return await OrderService.SearchOrderItems(Order.Id, UsesStock, search, token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return [];
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to search order items");
            Snackbar.Add(Localizer[Langs.CouldNotLoadData], Severity.Error);
            return [];
        }
    }

    private async Task SelectChoice(OrderItemOption? choice)
    {
        if (!CanEdit || !Editing || _busy || choice == _form.Choice)
            return;

        ChangeSource(_fromStock);
        if (choice is null)
            return;

        _busy = true;
        try
        {
            var product = await ProductService.GetProduct(choice.ProductId);
            if (product?.Unit == null)
            {
                Snackbar.Add(Localizer[Langs.OrderItemUnavailable], Severity.Error);
                return;
            }

            _product = product;
            _fields = product.Parameters.Select(p => new OrderItemValue(p.ParameterId, p.Name, p.Unit?.Symbol,
                p.ValueType ?? Enums.ValueType.Text, p.IsRequired, string.Empty)).ToList();
            var form = new OrderItemFormModel
            {
                Choice = choice,
                UnitId = product.Unit.Id,
                PurchasePrice = Order.Kind == OrderKind.Purchase ? product.PurchasePrice : null,
                SellingPrice = Order.Kind.UsesSellingPrice() ? product.SellingPrice : null,
                VatRate = choice.VatRate ?? (decimal?)product.TaxRate ?? 0m,
                Currency = choice.Currency ?? product.Currency ?? Enums.Currency.PLN
            };
            if (UsesStock)
            {
                var source = Units.FirstOrDefault(u => u.Id == choice.StockUnitId);
                if (source != null)
                {
                    form.PurchasePrice = ConvertPrice(choice.PurchasePrice, source, product.Unit);
                    form.SellingPrice = Order.Kind.UsesSellingPrice()
                        ? choice.SellingPrice.HasValue ? ConvertPrice(choice.SellingPrice, source, product.Unit) : product.SellingPrice : null;
                }
            }
            _draft = new OrderItemEdit(form);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to load product {ProductId} for order {OrderId}", choice.ProductId, Order.Id);
            ChangeSource(_fromStock);
            Snackbar.Add(Localizer[Langs.CouldNotLoadData], Severity.Error);
        }
        finally
        {
            _busy = false;
        }
    }

    // Only the product unit and its direct derivatives are offered.
    private decimal Factor(UnitDTO unit) => unit.Id == _product!.Unit!.Id ? 1m : unit.ParentUnitConversionRate!.Value;

    private decimal? ConvertPrice(decimal? price, UnitDTO source, UnitDTO target)
    {
        if (price is null)
            return null;
        var value = decimal.Round(price.Value * Factor(source) / Factor(target), 4, MidpointRounding.AwayFromZero);
        return value == 0 && price != 0 ? null : value;
    }

    private void ChangeUnit(int unitId)
    {
        var current = Units.FirstOrDefault(u => u.Id == _form.UnitId);
        var next = Units.FirstOrDefault(u => u.Id == unitId);
        if (current == null || next == null || current.Id == next.Id)
            return;
        var error = _draft.ReadNumbers();
        if (error != OrderItemError.None)
        {
            Snackbar.Add(Localizer[Message(error)], Severity.Warning);
            return;
        }
        try
        {
            var quantity = _form.Quantity * Factor(next) / Factor(current);
            var purchase = ConvertPrice(_form.PurchasePrice, current, next);
            var selling = ConvertPrice(_form.SellingPrice, current, next);
            if (quantity is decimal value && decimal.Round(value, 4) != value)
            {
                Snackbar.Add(Localizer[Langs.OrderItemInvalidQuantity], Severity.Warning);
                return;
            }
            if (Order.Kind == OrderKind.Purchase && _form.PurchasePrice.HasValue && purchase is null ||
                Order.Kind.UsesSellingPrice() && _form.SellingPrice.HasValue && selling is null)
                Snackbar.Add(Localizer[Langs.OrderItemInvalidPrice], Severity.Warning);
            _form.PurchasePrice = purchase;
            _form.SellingPrice = selling;
            _form.Quantity = quantity;
            _form.UnitId = next.Id;
            _draft = new OrderItemEdit(_form);
        }
        catch (OverflowException)
        {
            Snackbar.Add(Localizer[Langs.OrderItemInvalidQuantity], Severity.Warning);
        }
    }

    private async Task PickLocation()
    {
        if (!CanEdit || !Editing || UsesStock || _busy)
            return;
        var dialog = await DialogService.ShowAsync<SelectLocationDialog>(Localizer[Langs.AddLocation]);
        if (await dialog.Result is { Canceled: false, Data: WarehouseLocationDTO location })
        {
            _form.PlannedLocation = location.Warehouse is null ? null : new OrderItemLocation(
                location.Warehouse.Id, location.Sector?.Id, location.Row?.Id, location.Slot?.Id,
                OrderItemLocation.Format(location.Warehouse.Name, location.Sector?.Name, location.Row?.Name, location.Slot?.Name));
        }
    }

    private async Task SaveRow(OrderItemDTO item)
    {
        if (!CanEdit || _busy || !HasChanges(item))
            return;

        var edit = EditFor(item);
        var error = edit.ReadNumbers();
        if (error == OrderItemError.None)
            error = edit.Model.Validate(Order.OrderDate, ParametersFor(item));
        if (error != OrderItemError.None)
        {
            if (error is OrderItemError.InvalidParameter or OrderItemError.InvalidPrice)
                _expandAll = true;
            Snackbar.Add(Localizer[Message(error)], Severity.Warning);
            return;
        }

        var model = edit.Model with
        {
            Values = edit.Model.Values.ToDictionary(p => p.Key, p => p.Value.Trim()),
            Note = edit.Model.Note?.Trim()
        };
        await Save(() => OrderService.SaveOrderItem(Order.Id, model), async () =>
        {
            if (item.Id == 0)
            {
                CancelDraft();
                await ReloadRows();
            }
            else
            {
                _edits[item.Id] = new OrderItemEdit(model);
                await RefreshTotals();
            }
        }, item.Id);
    }

    private async Task DeleteSelectedItems()
    {
        if (!CanModifySelection)
            return;
        var options = new DialogParameters<ConfirmDeleteDialog> { { d => d.ContentText, Localizer[Langs.OrderItemsDeletePrompt].Value } };
        var dialog = await DialogService.ShowAsync<ConfirmDeleteDialog>(Localizer[Langs.DeletionConfirmation], options);
        if (await dialog.Result is not { Canceled: false })
            return;
        var ids = _selected.ToArray();
        await Save(() => OrderService.DeleteOrderItems(Order.Id, ids), async () =>
        {
            foreach (var id in ids)
                _edits.Remove(id);
            _selected.Clear();
            await ReloadRows();
        });
    }

    private async Task SetCompletionDate()
    {
        if (!CanModifySelection)
            return;
        var options = new DialogParameters<OrderItemsDateDialog> { { d => d.Minimum, Order.OrderDate.Date } };
        var dialog = await DialogService.ShowAsync<OrderItemsDateDialog>(Localizer[Langs.SetOrderItemsDueDate], options);
        if (await dialog.Result is not { Canceled: false, Data: DateTime date })
            return;
        var ids = _selected.ToArray();
        await Save(() => OrderService.SetOrderItemsDueDate(Order.Id, ids, date), () =>
        {
            foreach (var id in ids)
                _edits[id].ApplySavedDate(date.Date);
            _selected.Clear();
            return Task.CompletedTask;
        });
    }

    private async Task Save(Func<Task<OrderItemError>> action, Func<Task> onSaved, int? rowId = null)
    {
        if (!CanEdit || _busy)
            return;
        _busy = true;
        _savingId = rowId;
        try
        {
            var result = await action();
            if (result == OrderItemError.None)
                await onSaved();
            else
                Snackbar.Add(Localizer[Message(result)], Severity.Error);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to save items for order {OrderId}", Order.Id);
            Snackbar.Add(Localizer[Langs.ErrorOccured], Severity.Error);
        }
        finally
        {
            _savingId = null;
            _busy = false;
        }
    }

    private async Task ReloadRows()
    {
        // Inserts and deletes shift page offsets. Keep other edits by item ID.
        _batches.Clear();
        _loaded.Clear();
        foreach (var id in _edits.Where(pair => !pair.Value.HasChanges).Select(pair => pair.Key).ToArray())
            _edits.Remove(id);
        await RefreshTotals();
        _revision++;
    }

    private static string Message(OrderItemError error) => error switch
    {
        OrderItemError.InvalidQuantity => Langs.OrderItemInvalidQuantity,
        OrderItemError.InvalidPrice => Langs.OrderItemInvalidPrice,
        OrderItemError.InvalidDate => Langs.OrderItemInvalidDate,
        OrderItemError.InvalidParameter => Langs.OrderItemInvalidParameter,
        OrderItemError.Unavailable => Langs.OrderItemUnavailable,
        OrderItemError.InsufficientStock => Langs.OrderItemInsufficientStock,
        OrderItemError.InUse => Langs.OrderItemInUse,
        _ => Langs.ErrorOccured
    };

    private const int BatchSize = 100;
    private readonly Dictionary<int, Task<IReadOnlyList<OrderItemDTO>>> _batches = [];
    private readonly CancellationTokenSource _lifetime = new();
    private bool _itemsLoadFailed;

    private async Task<GridData<OrderItemDTO>> LoadOrderItems(GridStateVirtualize<OrderItemDTO> state, CancellationToken cancellationToken)
    {
        var first = Editing ? 1 : 0;
        var start = Math.Max(0, state.StartIndex - first);
        var end = Math.Min(state.StartIndex + state.Count - first, ItemCount);
        var rows = new List<OrderItemDTO>();
        if (state.StartIndex == 0 && _draftRow != null && state.Count > 0)
            rows.Add(_draftRow);
        try
        {
            for (var index = start; index < end;)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var offset = index / BatchSize * BatchSize;
                if (!_batches.TryGetValue(offset, out var request))
                {
                    // Overlapping viewport requests share the same fetch until the order is closed.
                    request = OrderService.GetOrderItems(Order.Id, offset, BatchSize, _lifetime.Token);
                    _batches.Add(offset, request);
                }

                var batch = await request.WaitAsync(cancellationToken);
                foreach (var loaded in batch)
                {
                    if (_loaded.Add(loaded.Id))
                        EditFor(loaded);
                }
                var batchEnd = Math.Min(end, offset + batch.Count);
                if (batchEnd <= index)
                    break;

                for (; index < batchEnd; index++)
                    rows.Add(batch[index - offset]);
            }

            _itemsLoadFailed = false;
            return new GridData<OrderItemDTO> { Items = rows, TotalItems = ItemCount + first };
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested || _lifetime.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to load items for order {OrderId}", Order.Id);
            _batches.Clear();
            _itemsLoadFailed = true;
            return new GridData<OrderItemDTO> { Items = [], TotalItems = 0 };
        }
    }

    public ValueTask DisposeAsync()
    {
        _lifetime.Cancel();
        _lifetime.Dispose();
        Dispose();
        return ValueTask.CompletedTask;
    }
}
