using System.ComponentModel.DataAnnotations;

namespace Session001.Data.DTOs.Procurement
{
    /// <summary>
    /// DTO for creating a new tool profile (P1-S01)
    /// </summary>
    public class CreateToolDto
    {
        [Required(ErrorMessage = "Tool name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Make is required")]
        [StringLength(50, ErrorMessage = "Make cannot exceed 50 characters")]
        public string Make { get; set; } = string.Empty;

        [Required(ErrorMessage = "Model is required")]
        [StringLength(50, ErrorMessage = "Model cannot exceed 50 characters")]
        public string Model { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "SKU cannot exceed 50 characters")]
        public string? SKU { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [StringLength(50, ErrorMessage = "Category cannot exceed 50 characters")]
        public string Category { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }

        public int? SupplierID { get; set; }

        [StringLength(100, ErrorMessage = "Warranty provider cannot exceed 100 characters")]
        public string? WarrantyProvider { get; set; }

        public DateTime? WarrantyStartDate { get; set; }

        public DateTime? WarrantyEndDate { get; set; }
    }

    /// <summary>
    /// DTO for recording procurement details (P1-S02)
    /// </summary>
    public class RecordProcurementDto
    {
        public int ToolID { get; set; }

        [Required(ErrorMessage = "PO Number is required")]
        [StringLength(50, ErrorMessage = "PO Number cannot exceed 50 characters")]
        public string PONumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Supplier ID is required")]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Procurement date is required")]
        public DateTime ProcurementDate { get; set; }

        [Required(ErrorMessage = "Unit cost is required")]
        [Range(0.01, 999999999, ErrorMessage = "Unit cost must be greater than 0")]
        public decimal UnitCost { get; set; }

        [Required(ErrorMessage = "Currency is required")]
        [StringLength(3, MinimumLength = 3, ErrorMessage = "Currency must be 3 characters (ISO code)")]
        public string Currency { get; set; } = "USD";

        public decimal? BaseCurrencyValue { get; set; }

        public int? ProcurementOrderID { get; set; }
    }

    /// <summary>
    /// DTO for receiving a tool (P1-S03)
    /// </summary>
    public class ReceiveToolDto
    {
        public int ToolID { get; set; }

        [Required(ErrorMessage = "PO Number is required")]
        public string PONumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Quantity received is required")]
        [Range(1, 1000, ErrorMessage = "Quantity must be between 1 and 1000")]
        public int QuantityReceived { get; set; }

        public DateTime ReceivedDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }
    }

    /// <summary>
    /// DTO for quality check (P1-S04)
    /// </summary>
    public class QualityCheckDto
    {
        public int ToolID { get; set; }

        [Required(ErrorMessage = "Check type is required")]
        [StringLength(50)]
        public string CheckType { get; set; } = "Initial"; // Initial, Return, Post-Repair

        [Required(ErrorMessage = "Outcome is required")]
        [StringLength(50)]
        public string Outcome { get; set; } = string.Empty; // Pass, Fail

        [StringLength(1000)]
        public string? ChecklistItems { get; set; }

        [StringLength(2000)]
        public string? FailureReason { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public List<string>? PhotoAttachments { get; set; }

        [StringLength(100)]
        public string? InspectorName { get; set; }
    }

    /// <summary>
    /// DTO for setting pricing parameters (P1-S07)
    /// </summary>
    public class SetPricingDto
    {
        public int ToolID { get; set; }

        [Required(ErrorMessage = "Pricing model is required")]
        [StringLength(50)]
        public string PricingModel { get; set; } = string.Empty; // Daily, Weekly, Monthly

        [Range(0, 99999, ErrorMessage = "Daily rate must be between 0 and 99999")]
        public decimal? DailyRate { get; set; }

        [Range(0, 99999, ErrorMessage = "Weekly rate must be between 0 and 99999")]
        public decimal? WeeklyRate { get; set; }

        [Range(0, 99999, ErrorMessage = "Monthly rate must be between 0 and 99999")]
        public decimal? MonthlyRate { get; set; }

        [Range(0, 99999, ErrorMessage = "Deposit must be between 0 and 99999")]
        public decimal? DepositAmount { get; set; }

        [Required(ErrorMessage = "Effective date is required")]
        public DateTime EffectiveDate { get; set; }

        [Range(0, 100, ErrorMessage = "Discount must be between 0 and 100")]
        public decimal? DiscountPercentage { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }

    /// <summary>
    /// DTO for depreciation configuration (P1-S08)
    /// </summary>
    public class SetDepreciationDto
    {
        public int ToolID { get; set; }

        [Required(ErrorMessage = "Depreciation method is required")]
        [StringLength(50)]
        public string DepreciationMethod { get; set; } = "Straight-Line";

        [Required(ErrorMessage = "Useful life is required")]
        [Range(1, 600, ErrorMessage = "Useful life must be between 1 and 600 months")]
        public int UsefulLifeMonths { get; set; }

        [Range(0, 999999, ErrorMessage = "Salvage value must be between 0 and 999999")]
        public decimal? SalvageValue { get; set; }
    }

    /// <summary>
    /// DTO for assigning storage location (P1-S09)
    /// </summary>
    public class AssignLocationDto
    {
        public int ToolID { get; set; }

        [Required(ErrorMessage = "Storage bin is required")]
        [StringLength(50)]
        public string StorageBin { get; set; } = string.Empty;

        [StringLength(50)]
        public string? StorageRack { get; set; }

        [StringLength(50)]
        public string? StorageZone { get; set; }
    }

    /// <summary>
    /// DTO for supplier return (P1-S06)
    /// </summary>
    public class SupplierReturnDto
    {
        public int ToolID { get; set; }

        [Required(ErrorMessage = "RMA number is required")]
        [StringLength(50)]
        public string RMANumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Return reason is required")]
        [StringLength(1000)]
        public string ReturnReason { get; set; } = string.Empty;

        public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
