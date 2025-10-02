using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Session001.Data.Entities
{
    /// <summary>
    /// Represents a physical tool in the inventory system
    /// </summary>
    [Table("Tool", Schema = "Inventory")]
    public class Tool
    {
        [Key]
        public int ToolID { get; set; }

        /// <summary>
        /// System-generated unique identifier for QR/Barcode
        /// </summary>
        [Required]
        [StringLength(50)]
        public string ToolUID { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Make { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Model { get; set; } = string.Empty;

        [StringLength(50)]
        public string? SKU { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Current status: Received, QC-Passed, QC-Failed, Ready, Allocated, Out-On-Use, Under-Repair, etc.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Received";

        /// <summary>
        /// Condition grade: A (Excellent), B (Good), C (Fair), D (Poor)
        /// </summary>
        [StringLength(1)]
        public string? ConditionGrade { get; set; }

        // Foreign Keys
        public int? SupplierID { get; set; }
        public int? ProcurementOrderID { get; set; }
        public int? CurrentLocationID { get; set; }

        // Procurement Details
        public DateTime? ProcurementDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? UnitCost { get; set; }

        [StringLength(3)]
        public string? Currency { get; set; } = "USD";

        [Column(TypeName = "decimal(18,2)")]
        public decimal? BaseCurrencyValue { get; set; }

        // Warranty
        public DateTime? WarrantyStartDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }

        [StringLength(100)]
        public string? WarrantyProvider { get; set; }

        // Pricing
        [Column(TypeName = "decimal(18,2)")]
        public decimal? DailyRentalRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? WeeklyRentalRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MonthlyRentalRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DepositAmount { get; set; }

        // Depreciation
        [StringLength(50)]
        public string? DepreciationMethod { get; set; }

        public int? UsefulLifeMonths { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? CurrentBookValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? SalvageValue { get; set; }

        // Location
        [StringLength(50)]
        public string? StorageBin { get; set; }

        [StringLength(50)]
        public string? StorageRack { get; set; }

        [StringLength(50)]
        public string? StorageZone { get; set; }

        // QR/Barcode
        [StringLength(200)]
        public string? QRCodeData { get; set; }

        [StringLength(200)]
        public string? BarcodeData { get; set; }

        // Flags
        public bool IsActive { get; set; } = true;
        public bool IsAvailableForUse { get; set; } = false;

        // Audit
        public Guid rowguid { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        // Navigation Properties
        public virtual Supplier? Supplier { get; set; }
        public virtual ProcurementOrder? ProcurementOrder { get; set; }
        public virtual ICollection<QualityCheck> QualityChecks { get; set; } = new List<QualityCheck>();
        public virtual ICollection<ToolMovement> ToolMovements { get; set; } = new List<ToolMovement>();
        public virtual ICollection<ToolPricingHistory> PricingHistory { get; set; } = new List<ToolPricingHistory>();
    }
}
