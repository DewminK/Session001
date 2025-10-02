using System.ComponentModel.DataAnnotations;

namespace Session001.Data.DTOs.Procurement
{
    /// <summary>
    /// DTO for creating a new supplier
    /// </summary>
    public class CreateSupplierDto
    {
        [Required(ErrorMessage = "Supplier name is required")]
        [StringLength(100, ErrorMessage = "Supplier name cannot exceed 100 characters")]
        public string SupplierName { get; set; } = string.Empty;

        [StringLength(50)]
        public string? SupplierCode { get; set; }

        [StringLength(200)]
        public string? ContactPerson { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100)]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone format")]
        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(50)]
        public string? State { get; set; }

        [StringLength(20)]
        public string? PostalCode { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        [StringLength(50)]
        public string? TaxID { get; set; }

        [StringLength(20)]
        public string? PaymentTerms { get; set; }
    }

    /// <summary>
    /// DTO for updating supplier
    /// </summary>
    public class UpdateSupplierDto
    {
        [Required]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Supplier name is required")]
        [StringLength(100)]
        public string SupplierName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? ContactPerson { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(500)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(50)]
        public string? Country { get; set; }

        public bool IsActive { get; set; }
    }

    /// <summary>
    /// DTO for creating procurement order
    /// </summary>
    public class CreateProcurementOrderDto
    {
        [Required(ErrorMessage = "PO Number is required")]
        [StringLength(50)]
        public string PONumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Supplier ID is required")]
        public int SupplierID { get; set; }

        [Required(ErrorMessage = "Order date is required")]
        public DateTime OrderDate { get; set; }

        public DateTime? ExpectedDeliveryDate { get; set; }

        [Required(ErrorMessage = "Currency is required")]
        [StringLength(3, MinimumLength = 3)]
        public string Currency { get; set; } = "USD";

        [StringLength(500)]
        public string? Notes { get; set; }

        public List<CreateProcurementOrderLineDto> OrderLines { get; set; } = new();
    }

    /// <summary>
    /// DTO for procurement order line
    /// </summary>
    public class CreateProcurementOrderLineDto
    {
        public int LineNumber { get; set; }

        [Required(ErrorMessage = "Item description is required")]
        [StringLength(100)]
        public string ItemDescription { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Make { get; set; }

        [StringLength(50)]
        public string? Model { get; set; }

        [StringLength(50)]
        public string? SKU { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10000")]
        public int QuantityOrdered { get; set; }

        [Required(ErrorMessage = "Unit price is required")]
        [Range(0.01, 999999, ErrorMessage = "Unit price must be greater than 0")]
        public decimal UnitPrice { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
