using Session001.Data.DTOs.Procurement;

namespace Session001.Services.Interfaces
{
    /// <summary>
    /// Service interface for tool management in procurement phase
    /// </summary>
    public interface IToolService
    {
        // P1-S01: Create Tool Profile
        Task<ToolDto> CreateToolAsync(CreateToolDto dto, string? createdBy = null);

        // P1-S02: Record Procurement Details
        Task<ToolDto> RecordProcurementAsync(RecordProcurementDto dto, string? modifiedBy = null);

        // P1-S03: Receive Tool
        Task<ToolDto> ReceiveToolAsync(ReceiveToolDto dto, string? modifiedBy = null);

        // P1-S05: Register Tool & Generate UID
        Task<ToolDto> GenerateToolUIDAsync(int toolId, string? modifiedBy = null);

        // P1-S06: Return to Supplier
        Task<ToolDto> ReturnToSupplierAsync(SupplierReturnDto dto, string? modifiedBy = null);

        // P1-S07: Set Pricing
        Task<PricingHistoryDto> SetPricingAsync(SetPricingDto dto, string? createdBy = null);

        // P1-S08: Configure Depreciation
        Task<ToolDto> SetDepreciationAsync(SetDepreciationDto dto, string? modifiedBy = null);
        Task<DepreciationScheduleDto> GetDepreciationScheduleAsync(int toolId);

        // P1-S09: Assign Storage Location
        Task<ToolDto> AssignLocationAsync(AssignLocationDto dto, string? modifiedBy = null);

        // P1-S10: Mark Ready for Use
        Task<ToolDto> MarkReadyForUseAsync(int toolId, string? modifiedBy = null);

        // General CRUD
        Task<ToolDto?> GetToolByIdAsync(int toolId);
        Task<ToolDto?> GetToolByUIDAsync(string toolUID);
        Task<PagedResult<ToolDto>> GetToolsAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, string? status = null, string? category = null);
        Task<ToolDto> UpdateToolAsync(int toolId, CreateToolDto dto, string? modifiedBy = null);
        Task<bool> DeleteToolAsync(int toolId);
        Task<bool> ToolExistsAsync(int toolId);

        // Pricing History
        Task<List<PricingHistoryDto>> GetPricingHistoryAsync(int toolId);

        // Generate QR Code
        Task<string> GenerateQRCodeAsync(int toolId);
    }
}
