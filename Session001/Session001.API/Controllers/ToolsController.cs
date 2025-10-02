using Microsoft.AspNetCore.Mvc;
using Session001.Data.DTOs.Procurement;
using Session001.Services.Interfaces;

namespace Session001.API.Controllers
{
    /// <summary>
    /// Controller for managing tools in the inventory procurement phase
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ToolsController : ControllerBase
    {
        private readonly IToolService _toolService;
        private readonly ILogger<ToolsController> _logger;

        public ToolsController(IToolService toolService, ILogger<ToolsController> logger)
        {
            _toolService = toolService;
            _logger = logger;
        }

        /// <summary>
        /// P1-S01: Create a new tool profile
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ToolDto>> CreateTool([FromBody] CreateToolDto dto)
        {
            try
            {
                var tool = await _toolService.CreateToolAsync(dto, User.Identity?.Name);
                return CreatedAtAction(nameof(GetToolById), new { id = tool.ToolID }, tool);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating tool");
                return StatusCode(500, "An error occurred while creating the tool");
            }
        }

        /// <summary>
        /// Get all tools with pagination and filtering
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<ToolDto>>> GetTools(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? status = null,
            [FromQuery] string? category = null)
        {
            try
            {
                var result = await _toolService.GetToolsAsync(pageNumber, pageSize, searchTerm, status, category);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tools");
                return StatusCode(500, "An error occurred while retrieving tools");
            }
        }

        /// <summary>
        /// Get tool by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ToolDto>> GetToolById(int id)
        {
            try
            {
                var tool = await _toolService.GetToolByIdAsync(id);
                if (tool == null)
                {
                    return NotFound($"Tool with ID {id} not found");
                }
                return Ok(tool);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tool {ToolId}", id);
                return StatusCode(500, "An error occurred while retrieving the tool");
            }
        }

        /// <summary>
        /// Get tool by UID (for QR code scanning)
        /// </summary>
        [HttpGet("by-uid/{toolUid}")]
        public async Task<ActionResult<ToolDto>> GetToolByUID(string toolUid)
        {
            try
            {
                var tool = await _toolService.GetToolByUIDAsync(toolUid);
                if (tool == null)
                {
                    return NotFound($"Tool with UID {toolUid} not found");
                }
                return Ok(tool);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tool by UID {ToolUID}", toolUid);
                return StatusCode(500, "An error occurred while retrieving the tool");
            }
        }

        /// <summary>
        /// P1-S02: Record procurement details for a tool
        /// </summary>
        [HttpPost("{id}/procurement")]
        public async Task<ActionResult<ToolDto>> RecordProcurement(int id, [FromBody] RecordProcurementDto dto)
        {
            try
            {
                if (id != dto.ToolID)
                {
                    return BadRequest("Tool ID mismatch");
                }

                var tool = await _toolService.RecordProcurementAsync(dto, User.Identity?.Name);
                return Ok(tool);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording procurement for tool {ToolId}", id);
                return StatusCode(500, "An error occurred while recording procurement");
            }
        }

        /// <summary>
        /// P1-S03: Receive tool against a PO
        /// </summary>
        [HttpPost("{id}/receive")]
        public async Task<ActionResult<ToolDto>> ReceiveTool(int id, [FromBody] ReceiveToolDto dto)
        {
            try
            {
                if (id != dto.ToolID)
                {
                    return BadRequest("Tool ID mismatch");
                }

                var tool = await _toolService.ReceiveToolAsync(dto, User.Identity?.Name);
                return Ok(tool);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error receiving tool {ToolId}", id);
                return StatusCode(500, "An error occurred while receiving the tool");
            }
        }

        /// <summary>
        /// P1-S05: Generate unique UID and QR code for tool
        /// </summary>
        [HttpPost("{id}/generate-uid")]
        public async Task<ActionResult<ToolDto>> GenerateUID(int id)
        {
            try
            {
                var tool = await _toolService.GenerateToolUIDAsync(id, User.Identity?.Name);
                return Ok(tool);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating UID for tool {ToolId}", id);
                return StatusCode(500, "An error occurred while generating UID");
            }
        }

        /// <summary>
        /// P1-S05: Get QR code for tool
        /// </summary>
        [HttpGet("{id}/qrcode")]
        public async Task<ActionResult<string>> GetQRCode(int id)
        {
            try
            {
                var qrCode = await _toolService.GenerateQRCodeAsync(id);
                return Ok(new { ToolID = id, QRCodeData = qrCode });
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating QR code for tool {ToolId}", id);
                return StatusCode(500, "An error occurred while generating QR code");
            }
        }

        /// <summary>
        /// P1-S06: Return tool to supplier
        /// </summary>
        [HttpPost("{id}/return-to-supplier")]
        public async Task<ActionResult<ToolDto>> ReturnToSupplier(int id, [FromBody] SupplierReturnDto dto)
        {
            try
            {
                if (id != dto.ToolID)
                {
                    return BadRequest("Tool ID mismatch");
                }

                var tool = await _toolService.ReturnToSupplierAsync(dto, User.Identity?.Name);
                return Ok(tool);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error returning tool {ToolId} to supplier", id);
                return StatusCode(500, "An error occurred while processing the return");
            }
        }

        /// <summary>
        /// P1-S07: Set pricing for tool
        /// </summary>
        [HttpPost("{id}/pricing")]
        public async Task<ActionResult<PricingHistoryDto>> SetPricing(int id, [FromBody] SetPricingDto dto)
        {
            try
            {
                if (id != dto.ToolID)
                {
                    return BadRequest("Tool ID mismatch");
                }

                var pricing = await _toolService.SetPricingAsync(dto, User.Identity?.Name);
                return Ok(pricing);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting pricing for tool {ToolId}", id);
                return StatusCode(500, "An error occurred while setting pricing");
            }
        }

        /// <summary>
        /// Get pricing history for tool
        /// </summary>
        [HttpGet("{id}/pricing-history")]
        public async Task<ActionResult<List<PricingHistoryDto>>> GetPricingHistory(int id)
        {
            try
            {
                var history = await _toolService.GetPricingHistoryAsync(id);
                return Ok(history);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving pricing history for tool {ToolId}", id);
                return StatusCode(500, "An error occurred while retrieving pricing history");
            }
        }

        /// <summary>
        /// P1-S08: Configure depreciation for tool
        /// </summary>
        [HttpPost("{id}/depreciation")]
        public async Task<ActionResult<ToolDto>> SetDepreciation(int id, [FromBody] SetDepreciationDto dto)
        {
            try
            {
                if (id != dto.ToolID)
                {
                    return BadRequest("Tool ID mismatch");
                }

                var tool = await _toolService.SetDepreciationAsync(dto, User.Identity?.Name);
                return Ok(tool);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting depreciation for tool {ToolId}", id);
                return StatusCode(500, "An error occurred while setting depreciation");
            }
        }

        /// <summary>
        /// P1-S08: Get depreciation schedule preview
        /// </summary>
        [HttpGet("{id}/depreciation-schedule")]
        public async Task<ActionResult<DepreciationScheduleDto>> GetDepreciationSchedule(int id)
        {
            try
            {
                var schedule = await _toolService.GetDepreciationScheduleAsync(id);
                return Ok(schedule);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving depreciation schedule for tool {ToolId}", id);
                return StatusCode(500, "An error occurred while retrieving depreciation schedule");
            }
        }

        /// <summary>
        /// P1-S09: Assign storage location for tool
        /// </summary>
        [HttpPost("{id}/location")]
        public async Task<ActionResult<ToolDto>> AssignLocation(int id, [FromBody] AssignLocationDto dto)
        {
            try
            {
                if (id != dto.ToolID)
                {
                    return BadRequest("Tool ID mismatch");
                }

                var tool = await _toolService.AssignLocationAsync(dto, User.Identity?.Name);
                return Ok(tool);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning location for tool {ToolId}", id);
                return StatusCode(500, "An error occurred while assigning location");
            }
        }

        /// <summary>
        /// P1-S10: Mark tool as ready for use
        /// </summary>
        [HttpPost("{id}/mark-ready")]
        public async Task<ActionResult<ToolDto>> MarkReadyForUse(int id)
        {
            try
            {
                var tool = await _toolService.MarkReadyForUseAsync(id, User.Identity?.Name);
                return Ok(tool);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking tool {ToolId} as ready", id);
                return StatusCode(500, "An error occurred while marking tool as ready");
            }
        }

        /// <summary>
        /// Update tool details
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ToolDto>> UpdateTool(int id, [FromBody] CreateToolDto dto)
        {
            try
            {
                var tool = await _toolService.UpdateToolAsync(id, dto, User.Identity?.Name);
                return Ok(tool);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tool {ToolId}", id);
                return StatusCode(500, "An error occurred while updating the tool");
            }
        }

        /// <summary>
        /// Delete (deactivate) tool
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTool(int id)
        {
            try
            {
                var result = await _toolService.DeleteToolAsync(id);
                if (!result)
                {
                    return NotFound($"Tool with ID {id} not found");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tool {ToolId}", id);
                return StatusCode(500, "An error occurred while deleting the tool");
            }
        }
    }
}
