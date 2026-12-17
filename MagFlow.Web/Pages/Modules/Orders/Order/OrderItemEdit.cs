using System.Globalization;
using MagFlow.Shared.Models.FormModels;

namespace MagFlow.Web.Pages.Modules.Orders.Order;

// Keep input text (including unfinished numbers) outside the virtualized cells.
public sealed class OrderItemEdit(OrderItemFormModel saved)
{
    public OrderItemFormModel Model { get; } = saved with { Values = new(saved.Values) };
    public string Quantity { get; set; } = Format(saved.Quantity);
    public string PurchasePrice { get; set; } = Format(saved.PurchasePrice, true);
    public string SellingPrice { get; set; } = Format(saved.SellingPrice, true);
    public string ServiceValue { get; set; } = Format(saved.ServiceValue, true);
    public string VatRate { get; set; } = Format(saved.VatRate);

    public bool HasChanges => Model.Id == 0 ||
        Model.CompletionDate != saved.CompletionDate || Model.Currency != saved.Currency ||
        (Model.Note ?? "") != (saved.Note ?? "") ||
        Quantity != Format(saved.Quantity) || VatRate != Format(saved.VatRate) ||
        PurchasePrice != Format(saved.PurchasePrice, true) || SellingPrice != Format(saved.SellingPrice, true) ||
        ServiceValue != Format(saved.ServiceValue, true) ||
        Model.Values.Any(pair => pair.Value != saved.Values.GetValueOrDefault(pair.Key, string.Empty));

    public void ApplySavedDate(DateTime date)
    {
        saved.CompletionDate = date;
        Model.CompletionDate = date;
    }

    public OrderItemError ReadNumbers()
    {
        if (!TryRead(Quantity, out var quantity))
            return OrderItemError.InvalidQuantity;
        if (!TryRead(PurchasePrice, out var purchase) || !TryRead(SellingPrice, out var selling) ||
            !TryRead(ServiceValue, out var service) || !TryRead(VatRate, out var vat) || !vat.HasValue)
            return OrderItemError.InvalidPrice;

        Model.Quantity = quantity;
        Model.PurchasePrice = purchase;
        Model.SellingPrice = selling;
        Model.ServiceValue = service;
        Model.VatRate = vat.Value;
        return OrderItemError.None;
    }

    private static string Format(decimal? value, bool price = false) =>
        value?.ToString(price ? "0.00##" : "0.####", CultureInfo.CurrentCulture) ?? string.Empty;

    private static bool TryRead(string text, out decimal? value)
    {
        value = null;
        if (string.IsNullOrWhiteSpace(text))
            return true;
        if (!decimal.TryParse(text.Trim(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.CurrentCulture, out var number))
            return false;
        value = number;
        return true;
    }
}
