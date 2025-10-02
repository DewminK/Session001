using Session001.Data.DTOs.Procurement;

namespace Session001.Services.Interfaces
{
    /// <summary>
    /// Service interface for quality check operations (P1-S04)
    /// </summary>
    public interface IQualityCheckService
    {
        // P1-S04: Initial Quality Check
        Task<QualityCheckResponseDto> PerformQualityCheckAsync(QualityCheckDto dto, string? inspector = null);

        // Get quality checks for a tool
        Task<List<QualityCheckResponseDto>> GetQualityChecksByToolAsync(int toolId);

        // Get quality check by ID
        Task<QualityCheckResponseDto?> GetQualityCheckByIdAsync(int qualityCheckId);

        // Get all quality checks with filters
        Task<PagedResult<QualityCheckResponseDto>> GetQualityChecksAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? checkType = null,
            string? outcome = null,
            DateTime? fromDate = null,
            DateTime? toDate = null);

        // Generate damage report PDF
        Task<byte[]> GenerateDamageReportPdfAsync(int qualityCheckId);
    }
}
