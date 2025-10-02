using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Session001.Data.Entities
{
    /// <summary>
    /// Represents individual line items in a procurement order
    /// </summary>
    [Table("ProcurementOrderLine", Schema = "Inventory")]
    public class ProcurementOrderLine
    {
        [Key]
        public int ProcurementOrderLineID { get; set; }

        public int ProcurementOrderID { get; set; }

        public int LineNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string ItemDescription { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Make { get; set; }

        [StringLength(50)]
        public string? Model { get; set; }

        [StringLength(50)]
        public string? SKU { get; set; }

        public int QuantityOrdered { get; set; }

        public int QuantityReceived { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        // Audit
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navigation Properties
        public virtual ProcurementOrder ProcurementOrder { get; set; } = null!;
    }
}
