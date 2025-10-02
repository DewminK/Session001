using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Session001.Data;
using Session001.Data.DTOs.Procurement;
using Session001.Data.Entities;
using Session001.Services.Interfaces;

namespace Session001.Services.Implementations
{
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SupplierService> _logger;

        public SupplierService(ApplicationDbContext context, ILogger<SupplierService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SupplierDto> CreateSupplierAsync(CreateSupplierDto dto, string? createdBy = null)
        {
            try
            {
                var supplier = new Supplier
                {
                    SupplierName = dto.SupplierName,
                    SupplierCode = dto.SupplierCode,
                    ContactPerson = dto.ContactPerson,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Address = dto.Address,
                    City = dto.City,
                    State = dto.State,
                    PostalCode = dto.PostalCode,
                    Country = dto.Country,
                    TaxID = dto.TaxID,
                    PaymentTerms = dto.PaymentTerms,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy,
                    rowguid = Guid.NewGuid()
                };

                _context.Suppliers.Add(supplier);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Supplier {SupplierId} created successfully", supplier.SupplierID);

                return await GetSupplierByIdAsync(supplier.SupplierID) 
                    ?? throw new Exception("Failed to retrieve created supplier");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating supplier");
                throw;
            }
        }

        public async Task<SupplierDto> UpdateSupplierAsync(UpdateSupplierDto dto, string? modifiedBy = null)
        {
            try
            {
                var supplier = await _context.Suppliers.FindAsync(dto.SupplierID);
                if (supplier == null)
                {
                    throw new ArgumentException($"Supplier with ID {dto.SupplierID} not found");
                }

                supplier.SupplierName = dto.SupplierName;
                supplier.ContactPerson = dto.ContactPerson;
                supplier.Email = dto.Email;
                supplier.Phone = dto.Phone;
                supplier.Address = dto.Address;
                supplier.City = dto.City;
                supplier.Country = dto.Country;
                supplier.IsActive = dto.IsActive;
                supplier.ModifiedDate = DateTime.UtcNow;
                supplier.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Supplier {SupplierId} updated successfully", supplier.SupplierID);

                return await GetSupplierByIdAsync(supplier.SupplierID) 
                    ?? throw new Exception("Failed to retrieve updated supplier");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating supplier {SupplierId}", dto.SupplierID);
                throw;
            }
        }

        public async Task<SupplierDto?> GetSupplierByIdAsync(int supplierId)
        {
            try
            {
                return await _context.Suppliers
                    .Where(s => s.SupplierID == supplierId)
                    .Select(s => new SupplierDto
                    {
                        SupplierID = s.SupplierID,
                        SupplierName = s.SupplierName,
                        SupplierCode = s.SupplierCode,
                        ContactPerson = s.ContactPerson,
                        Email = s.Email,
                        Phone = s.Phone,
                        Address = s.Address,
                        City = s.City,
                        Country = s.Country,
                        IsActive = s.IsActive,
                        CreatedDate = s.CreatedDate
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving supplier {SupplierId}", supplierId);
                throw;
            }
        }

        public async Task<PagedResult<SupplierDto>> GetSuppliersAsync(
            int pageNumber = 1, 
            int pageSize = 20, 
            string? searchTerm = null, 
            bool? isActive = null)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 20;

                var query = _context.Suppliers.AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(s => 
                        s.SupplierName.Contains(searchTerm) || 
                        (s.SupplierCode != null && s.SupplierCode.Contains(searchTerm)));
                }

                if (isActive.HasValue)
                {
                    query = query.Where(s => s.IsActive == isActive.Value);
                }

                var totalCount = await query.CountAsync();

                var suppliers = await query
                    .OrderBy(s => s.SupplierName)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(s => new SupplierDto
                    {
                        SupplierID = s.SupplierID,
                        SupplierName = s.SupplierName,
                        SupplierCode = s.SupplierCode,
                        ContactPerson = s.ContactPerson,
                        Email = s.Email,
                        Phone = s.Phone,
                        City = s.City,
                        Country = s.Country,
                        IsActive = s.IsActive,
                        CreatedDate = s.CreatedDate
                    })
                    .ToListAsync();

                return new PagedResult<SupplierDto>
                {
                    Items = suppliers,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving suppliers");
                throw;
            }
        }

        public async Task<bool> DeleteSupplierAsync(int supplierId)
        {
            try
            {
                var supplier = await _context.Suppliers.FindAsync(supplierId);
                if (supplier == null)
                {
                    return false;
                }

                supplier.IsActive = false;
                supplier.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Supplier {SupplierId} marked as inactive", supplierId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting supplier {SupplierId}", supplierId);
                throw;
            }
        }

        public async Task<bool> SupplierExistsAsync(int supplierId)
        {
            return await _context.Suppliers.AnyAsync(s => s.SupplierID == supplierId && s.IsActive);
        }
    }
}
