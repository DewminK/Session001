using Session001.Data.DTOs.Procurement;

namespace Session001.Services.Interfaces
{
    /// <summary>
    /// Service interface for supplier management
    /// </summary>
    public interface ISupplierService
    {
        Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto, string? createdBy = null);
        Task<SupplierDto> UpdateSupplierAsync(UpdateSupplierDto dto, string? modifiedBy = null);
        Task<SupplierDto?> GetSupplierByIdAsync(int supplierId);
        Task<PagedResult<SupplierDto>> GetSuppliersAsync(int pageNumber = 1, int pageSize = 20, string? searchTerm = null, bool? isActive = null);
        Task<bool> DeleteSupplierAsync(int supplierId);
        Task<bool> SupplierExistsAsync(int supplierId);
    }
}
