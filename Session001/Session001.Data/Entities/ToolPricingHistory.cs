using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Session001.Data.Entities
{
    /// <summary>
    /// Tracks pricing changes for tools over time
    /// </summary>
    [Table("ToolPricingHistory", Schema = "Inventory")]
    public class ToolPricingHistory
    {
        [Key]
        public int PricingHistoryID { get; set; }

        public int ToolID { get; set; }

        public DateTime EffectiveDate { get; set; }

        [StringLength(50)]
        public string PricingModel { get; set; } = string.Empty; // Daily, Weekly, Monthly, Custom

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DailyRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? WeeklyRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MonthlyRate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DepositAmount { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal? DiscountPercentage { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Audit
        public DateTime CreatedDate { get; set; }

        [StringLength(100)]
        public string? CreatedBy { get; set; }

        // Navigation Properties
        public virtual Tool Tool { get; set; } = null!;
    }
}
