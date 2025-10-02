using Session001.Data.DTOs.Procurement;

namespace Session001.Services.Interfaces
{
    /// <summary>
    /// Service interface for procurement order management
    /// </summary>
    public interface IProcurementOrderService
    {
        Task<ProcurementOrderDto> CreateProcurementOrderAsync(CreateProcurementOrderDto dto, string? createdBy = null);
        Task<ProcurementOrderDto?> GetProcurementOrderByIdAsync(int procurementOrderId);
        Task<ProcurementOrderDto?> GetProcurementOrderByPONumberAsync(string poNumber, int supplierId);
        Task<PagedResult<ProcurementOrderDto>> GetProcurementOrdersAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? status = null,
            int? supplierId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null);
        Task<ProcurementOrderDto> UpdateOrderStatusAsync(int procurementOrderId, string status, string? modifiedBy = null);
        Task<bool> ValidatePOLineForReceivingAsync(string poNumber, int lineNumber, int quantityToReceive);
    }
}
