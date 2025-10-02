using Microsoft.AspNetCore.Mvc;
using Session001.Data.DTOs.Procurement;
using Session001.Services.Interfaces;

namespace Session001.API.Controllers
{
    /// <summary>
    /// Controller for supplier management
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class SuppliersController : ControllerBase
    {
        private readonly ISupplierService _supplierService;
        private readonly ILogger<SuppliersController> _logger;

        public SuppliersController(ISupplierService supplierService, ILogger<SuppliersController> logger)
        {
            _supplierService = supplierService;
            _logger = logger;
        }

        /// <summary>
        /// Create a new supplier
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<SupplierDto>> CreateSupplier([FromBody] CreateSupplierDto dto)
        {
            try
            {
                var supplier = await _supplierService.CreateSupplierAsync(dto, User.Identity?.Name);
                return CreatedAtAction(nameof(GetSupplierById), new { id = supplier.SupplierID }, supplier);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating supplier");
                return StatusCode(500, "An error occurred while creating the supplier");
            }
        }

        /// <summary>
        /// Get all suppliers with pagination and filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<SupplierDto>>> GetSuppliers(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? searchTerm = null,
            [FromQuery] bool? isActive = null)
        {
            try
            {
                var result = await _supplierService.GetSuppliersAsync(pageNumber, pageSize, searchTerm, isActive);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving suppliers");
                return StatusCode(500, "An error occurred while retrieving suppliers");
            }
        }

        /// <summary>
        /// Get supplier by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<SupplierDto>> GetSupplierById(int id)
        {
            try
            {
                var supplier = await _supplierService.GetSupplierByIdAsync(id);
                if (supplier == null)
                {
                    return NotFound($"Supplier with ID {id} not found");
                }
                return Ok(supplier);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving supplier {SupplierId}", id);
                return StatusCode(500, "An error occurred while retrieving the supplier");
            }
        }

        /// <summary>
        /// Update supplier
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<SupplierDto>> UpdateSupplier(int id, [FromBody] UpdateSupplierDto dto)
        {
            try
            {
                if (id != dto.SupplierID)
                {
                    return BadRequest("Supplier ID mismatch");
                }

                var supplier = await _supplierService.UpdateSupplierAsync(dto, User.Identity?.Name);
                return Ok(supplier);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating supplier {SupplierId}", id);
                return StatusCode(500, "An error occurred while updating the supplier");
            }
        }

        /// <summary>
        /// Delete (deactivate) supplier
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSupplier(int id)
        {
            try
            {
                var result = await _supplierService.DeleteSupplierAsync(id);
                if (!result)
                {
                    return NotFound($"Supplier with ID {id} not found");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting supplier {SupplierId}", id);
                return StatusCode(500, "An error occurred while deleting the supplier");
            }
        }
    }
}
