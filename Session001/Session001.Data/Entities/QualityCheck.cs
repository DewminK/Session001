using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Session001.Data.Entities
{
    /// <summary>
    /// Represents quality inspection records for tools
    /// </summary>
    [Table("QualityCheck", Schema = "Inventory")]
    public class QualityCheck
    {
        [Key]
        public int QualityCheckID { get; set; }

        public int ToolID { get; set; }

        [Required]
        [StringLength(50)]
        public string CheckType { get; set; } = string.Empty; // Initial, Return, Post-Repair, Periodic

        public DateTime InspectionDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Outcome { get; set; } = string.Empty; // Pass, Fail

        [StringLength(50)]
        public string? Severity { get; set; } // Minor, Major (for damage)

        [StringLength(1000)]
        public string? ChecklistItems { get; set; } // JSON or comma-separated checklist

        [StringLength(2000)]
        public string? FailureReason { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        [StringLength(500)]
        public string? PartsAffected { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? EstimatedRepairCost { get; set; }

        // Attachments (store file paths or URLs)
        [StringLength(2000)]
        public string? PhotoAttachments { get; set; } // JSON array of file paths

        [StringLength(2000)]
        public string? DocumentAttachments { get; set; }

        [StringLength(100)]
        public string? InspectorName { get; set; }

        [StringLength(100)]
        public string? InspectorID { get; set; }

        // For damage notifications
        public bool ClientNotified { get; set; } = false;
        public DateTime? ClientNotificationDate { get; set; }

        // Audit
        public Guid rowguid { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        // Navigation Properties
        public virtual Tool Tool { get; set; } = null!;
    }
}
