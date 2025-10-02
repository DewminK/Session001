using Microsoft.AspNetCore.Mvc;
using Session001.Data.DTOs.Procurement;
using Session001.Services.Interfaces;

namespace Session001.API.Controllers
{
    /// <summary>
    /// Controller for procurement order management
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ProcurementOrdersController : ControllerBase
    {
        private readonly IProcurementOrderService _procurementOrderService;
        private readonly ILogger<ProcurementOrdersController> _logger;

        public ProcurementOrdersController(
            IProcurementOrderService procurementOrderService,
            ILogger<ProcurementOrdersController> logger)
        {
            _procurementOrderService = procurementOrderService;
            _logger = logger;
        }

        /// <summary>
        /// Create a new procurement order
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ProcurementOrderDto>> CreateProcurementOrder([FromBody] CreateProcurementOrderDto dto)
        {
            try
            {
                var order = await _procurementOrderService.CreateProcurementOrderAsync(dto, User.Identity?.Name);
                return CreatedAtAction(nameof(GetProcurementOrderById), new { id = order.ProcurementOrderID }, order);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating procurement order");
                return StatusCode(500, "An error occurred while creating the procurement order");
            }
        }

        /// <summary>
        /// Get all procurement orders with filters
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<ProcurementOrderDto>>> GetProcurementOrders(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? status = null,
            [FromQuery] int? supplierId = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _procurementOrderService.GetProcurementOrdersAsync(
                    pageNumber, pageSize, status, supplierId, fromDate, toDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving procurement orders");
                return StatusCode(500, "An error occurred while retrieving procurement orders");
            }
        }

        /// <summary>
        /// Get procurement order by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ProcurementOrderDto>> GetProcurementOrderById(int id)
        {
            try
            {
                var order = await _procurementOrderService.GetProcurementOrderByIdAsync(id);
                if (order == null)
                {
                    return NotFound($"Procurement order with ID {id} not found");
                }
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving procurement order {ProcurementOrderId}", id);
                return StatusCode(500, "An error occurred while retrieving the procurement order");
            }
        }

        /// <summary>
        /// Get procurement order by PO number
        /// </summary>
        [HttpGet("by-po-number")]
        public async Task<ActionResult<ProcurementOrderDto>> GetProcurementOrderByPONumber(
            [FromQuery] string poNumber,
            [FromQuery] int supplierId)
        {
            try
            {
                var order = await _procurementOrderService.GetProcurementOrderByPONumberAsync(poNumber, supplierId);
                if (order == null)
                {
                    return NotFound($"Procurement order with PO number {poNumber} not found for supplier {supplierId}");
                }
                return Ok(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving procurement order by PO number {PONumber}", poNumber);
                return StatusCode(500, "An error occurred while retrieving the procurement order");
            }
        }

        /// <summary>
        /// Update procurement order status
        /// </summary>
        [HttpPut("{id}/status")]
        public async Task<ActionResult<ProcurementOrderDto>> UpdateOrderStatus(
            int id,
            [FromBody] string status)
        {
            try
            {
                var order = await _procurementOrderService.UpdateOrderStatusAsync(id, status, User.Identity?.Name);
                return Ok(order);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating procurement order status {ProcurementOrderId}", id);
                return StatusCode(500, "An error occurred while updating the procurement order status");
            }
        }

        /// <summary>
        /// Validate PO line for receiving
        /// </summary>
        [HttpGet("validate-receiving")]
        public async Task<ActionResult<bool>> ValidatePOLineForReceiving(
            [FromQuery] string poNumber,
            [FromQuery] int lineNumber,
            [FromQuery] int quantityToReceive)
        {
            try
            {
                var isValid = await _procurementOrderService.ValidatePOLineForReceivingAsync(
                    poNumber, lineNumber, quantityToReceive);
                
                return Ok(new { IsValid = isValid });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating PO line for receiving");
                return StatusCode(500, "An error occurred while validating the PO line");
            }
        }
    }
}
