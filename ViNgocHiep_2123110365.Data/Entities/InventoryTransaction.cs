using System.ComponentModel.DataAnnotations.Schema;
using ViNgocHiep_2123110365.Data.Enums;

namespace ViNgocHiep_2123110365.Data.Entities
{
    public class InventoryTransaction
    {
        public int Id { get; set; }
        public int ProductVariantId { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public int? ReferenceId { get; set; }
        public string? Note { get; set; }

        public Guid CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        public ProductVariant ProductVariant { get; set; } = null!;

        [ForeignKey("CreatedBy")]
        public User User { get; set; } = null!;
    }
}