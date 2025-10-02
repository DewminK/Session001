namespace Session001.Data.DTOs.Procurement
{
    /// <summary>
    /// DTO for tool response
    /// </summary>
    public class ToolDto
    {
        public int ToolID { get; set; }
        public string ToolUID { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string? SKU { get; set; }
        public string Category { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ConditionGrade { get; set; }
        public bool IsActive { get; set; }
        public bool IsAvailableForUse { get; set; }

        // Procurement Info
        public int? SupplierID { get; set; }
        public string? SupplierName { get; set; }
        public DateTime? ProcurementDate { get; set; }
        public decimal? UnitCost { get; set; }
        public string? Currency { get; set; }

        // Pricing
        public decimal? DailyRentalRate { get; set; }
        public decimal? WeeklyRentalRate { get; set; }
        public decimal? MonthlyRentalRate { get; set; }
        public decimal? DepositAmount { get; set; }

        // Depreciation
        public string? DepreciationMethod { get; set; }
        public int? UsefulLifeMonths { get; set; }
        public decimal? CurrentBookValue { get; set; }

        // Location
        public string? StorageBin { get; set; }
        public string? StorageRack { get; set; }
        public string? StorageZone { get; set; }

        // QR/Barcode
        public string? QRCodeData { get; set; }

        // Audit
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
    }

    /// <summary>
    /// DTO for supplier response
    /// </summary>
    public class SupplierDto
    {
        public int SupplierID { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string? SupplierCode { get; set; }
        public string? ContactPerson { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// DTO for procurement order response
    /// </summary>
    public class ProcurementOrderDto
    {
        public int ProcurementOrderID { get; set; }
        public string PONumber { get; set; } = string.Empty;
        public int SupplierID { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ActualDeliveryDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public List<ProcurementOrderLineDto> OrderLines { get; set; } = new();
    }

    /// <summary>
    /// DTO for procurement order line response
    /// </summary>
    public class ProcurementOrderLineDto
    {
        public int ProcurementOrderLineID { get; set; }
        public int LineNumber { get; set; }
        public string ItemDescription { get; set; } = string.Empty;
        public string? Make { get; set; }
        public string? Model { get; set; }
        public int QuantityOrdered { get; set; }
        public int QuantityReceived { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    /// <summary>
    /// DTO for quality check response
    /// </summary>
    public class QualityCheckResponseDto
    {
        public int QualityCheckID { get; set; }
        public int ToolID { get; set; }
        public string ToolName { get; set; } = string.Empty;
        public string CheckType { get; set; } = string.Empty;
        public DateTime InspectionDate { get; set; }
        public string Outcome { get; set; } = string.Empty;
        public string? Severity { get; set; }
        public string? FailureReason { get; set; }
        public string? Notes { get; set; }
        public List<string>? PhotoAttachments { get; set; }
        public string? InspectorName { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    /// <summary>
    /// DTO for pricing history response
    /// </summary>
    public class PricingHistoryDto
    {
        public int PricingHistoryID { get; set; }
        public int ToolID { get; set; }
        public DateTime EffectiveDate { get; set; }
        public string PricingModel { get; set; } = string.Empty;
        public decimal? DailyRate { get; set; }
        public decimal? WeeklyRate { get; set; }
        public decimal? MonthlyRate { get; set; }
        public decimal? DepositAmount { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CreatedBy { get; set; }
    }

    /// <summary>
    /// Paginated result wrapper
    /// </summary>
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }

    /// <summary>
    /// Depreciation schedule preview
    /// </summary>
    public class DepreciationScheduleDto
    {
        public int ToolID { get; set; }
        public decimal InitialCost { get; set; }
        public decimal SalvageValue { get; set; }
        public int UsefulLifeMonths { get; set; }
        public decimal MonthlyDepreciation { get; set; }
        public List<DepreciationPeriodDto> Schedule { get; set; } = new();
    }

    public class DepreciationPeriodDto
    {
        public int Month { get; set; }
        public DateTime Date { get; set; }
        public decimal DepreciationAmount { get; set; }
        public decimal AccumulatedDepreciation { get; set; }
        public decimal BookValue { get; set; }
    }
}
