using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Session001.Data.Entities
{
    /// <summary>
    /// Tracks physical movement of tools between locations
    /// </summary>
    [Table("ToolMovement", Schema = "Inventory")]
    public class ToolMovement
    {
        [Key]
        public int MovementID { get; set; }

        public int ToolID { get; set; }

        [Required]
        [StringLength(50)]
        public string MovementType { get; set; } = string.Empty; // Checkout, Check-in, Transfer, Dispatch-Repair, Return-Supplier

        public DateTime MovementDate { get; set; }

        [StringLength(100)]
        public string? FromLocation { get; set; }

        [StringLength(100)]
        public string? ToLocation { get; set; }

        [StringLength(100)]
        public string? FromLocationCode { get; set; }

        [StringLength(100)]
        public string? ToLocationCode { get; set; }

        // Geolocation
        [Column(TypeName = "decimal(10,7)")]
        public decimal? Latitude { get; set; }

        [Column(TypeName = "decimal(10,7)")]
        public decimal? Longitude { get; set; }

        [StringLength(100)]
        public string? PerformedBy { get; set; }

        [StringLength(100)]
        public string? PerformedByID { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [StringLength(100)]
        public string? ReferenceNumber { get; set; }

        public int? ProjectID { get; set; }
        public int? EmployeeID { get; set; }

        // Audit
        public Guid rowguid { get; set; }
        public DateTime CreatedDate { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        // Navigation Properties
        public virtual Tool Tool { get; set; } = null!;
    }
}
