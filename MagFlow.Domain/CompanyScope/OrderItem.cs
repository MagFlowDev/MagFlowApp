using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MagFlow.Domain.CompanyScope
{
    public class OrderItem : IBaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        public int OrderId {get; set; }
        [Required]
        public int ProductId { get; set; }
        public int? ItemId { get; set; }
        public int? SourceOrderItemId { get; set; }
        public int? UnitId { get; set; }
        public int? WarehouseId { get; set; }
        public int? SectorId { get; set; }
        public int? RowId { get; set; }
        public int? SlotId { get; set; }
        public DateTime? CompletionDate { get; set; }
        [Precision(18, 4)]
        public decimal? PurchasePrice { get; set; }
        [Precision(18, 4)]
        public decimal? SellingPrice { get; set; }
        [Precision(18, 4)]
        public decimal? ServiceValue { get; set; }
        [Required]
        [Precision(18, 4)]
        public decimal Quantity { get; set; }
        [Required]
        [Precision(18, 4)]
        public decimal Price { get; set; }
        [Required]
        [Precision(18, 4)]
        public decimal VatRate { get; set; }
        [Required]
        public Enums.Currency Currency { get; set; }
        public string? Note { get; set; }
        
        [ForeignKey(nameof(OrderId))]
        public Order? Order { get; set; }
        [ForeignKey(nameof(ProductId))]
        public Product? Product { get; set; }
        public Item? Item { get; set; }
        public OrderItem? SourceOrderItem { get; set; }
        public Unit? Unit { get; set; }
        public Warehouse? Warehouse { get; set; }
        public WarehouseSector? Sector { get; set; }
        public WarehouseSectorRow? Row { get; set; }
        public WarehouseSectorRowSlot? Slot { get; set; }
        public ICollection<OrderItemParameter> Parameters { get; set; } = [];
    }
}
