using System.ComponentModel.DataAnnotations;

namespace MagFlow.Shared.Models
{
    public enum OrderKind
    {
        Unknown = 0,
        [Display(Name = "OrderKindPurchase")] Purchase = 1,
        [Display(Name = "OrderKindSale")] Sale = 2,
        [Display(Name = "OrderKindService")] Service = 3,
        [Display(Name = "OrderKindMixed")] Mixed = 4,
        [Display(Name = "OrderKindInternal")] Internal = 5,
        [Display(Name = "OrderKindMaintenance")] Maintenance = 6,
        [Display(Name = "OrderKindRental")] Rental = 7,
        [Display(Name = "OrderKindComplaint")] Complaint = 8
    }

    public static class OrderKindExtensions
    {
        public static bool RequiresStockItem(this OrderKind kind) =>
            kind is OrderKind.Sale or OrderKind.Mixed or OrderKind.Rental;

        public static bool UsesSellingPrice(this OrderKind kind) =>
            kind is OrderKind.Sale or OrderKind.Mixed or OrderKind.Rental;

        public static bool UsesServiceValue(this OrderKind kind) =>
            kind is OrderKind.Service or OrderKind.Mixed or OrderKind.Maintenance;

        public static bool HasPlan(this OrderKind kind) =>
            kind is OrderKind.Purchase or OrderKind.Sale or OrderKind.Service or OrderKind.Mixed;

        public static bool RequiresClient(this OrderKind kind) =>
            kind is OrderKind.Sale or OrderKind.Service or OrderKind.Mixed or OrderKind.Maintenance or OrderKind.Rental;

        public static bool HasCompletionDate(this OrderKind kind) =>
            kind is OrderKind.Sale or OrderKind.Service or OrderKind.Mixed or OrderKind.Internal or OrderKind.Maintenance;

        public static bool HasPlannedWarehouse(this OrderKind kind) =>
            kind is OrderKind.Purchase or OrderKind.Internal;
    }
}
