using Microsoft.AspNetCore.Mvc;
using Session001.Data.DTOs.Procurement;
using Session001.Services.Interfaces;

namespace Session001.API.Controllers
{
    /// <summary>
    /// Controller for quality check operations (P1-S04)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class QualityChecksController : ControllerBase
    {
        private readonly IQualityCheckService _qualityCheckService;
        private readonly ILogger<QualityChecksController> _logger;

        public QualityChecksController(IQualityCheckService qualityCheckService, ILogger<QualityChecksController> logger)
        {
            _qualityCheckService = qualityCheckService;
            _logger = logger;
        }

        /// <summary>
        /// P1-S04: Perform quality check on a tool
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<QualityCheckResponseDto>> PerformQualityCheck([FromBody] QualityCheckDto dto)
        {
            try
            {
                var qualityCheck = await _qualityCheckService.PerformQualityCheckAsync(dto, User.Identity?.Name);
                return CreatedAtAction(nameof(GetQualityCheckById), new { id = qualityCheck.QualityCheckID }, qualityCheck);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing quality check");
                return StatusCode(500, "An error occurred while performing quality check");
            }
        }

        /// <summary>
        /// Get quality check by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<QualityCheckResponseDto>> GetQualityCheckById(int id)
        {
            try
            {
                var qualityCheck = await _qualityCheckService.GetQualityCheckByIdAsync(id);
                if (qualityCheck == null)
                {
                    return NotFound($"Quality check with ID {id} not found");
                }
                return Ok(qualityCheck);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quality check {QualityCheckId}", id);
                return StatusCode(500, "An error occurred while retrieving quality check");
            }
        }

        /// <summary>
        /// Get all quality checks for a tool
        /// </summary>
        [HttpGet("by-tool/{toolId}")]
        public async Task<ActionResult<List<QualityCheckResponseDto>>> GetQualityChecksByTool(int toolId)
        {
            try
            {
                var qualityChecks = await _qualityCheckService.GetQualityChecksByToolAsync(toolId);
                return Ok(qualityChecks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quality checks for tool {ToolId}", toolId);
                return StatusCode(500, "An error occurred while retrieving quality checks");
            }
        }

        /// <summary>
        /// Get quality checks with filters
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<QualityCheckResponseDto>>> GetQualityChecks(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? checkType = null,
            [FromQuery] string? outcome = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            try
            {
                var result = await _qualityCheckService.GetQualityChecksAsync(
                    pageNumber, pageSize, checkType, outcome, fromDate, toDate);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quality checks");
                return StatusCode(500, "An error occurred while retrieving quality checks");
            }
        }

        /// <summary>
        /// Generate damage report PDF
        /// </summary>
        [HttpGet("{id}/damage-report")]
        public async Task<ActionResult> GetDamageReport(int id)
        {
            try
            {
                var pdfBytes = await _qualityCheckService.GenerateDamageReportPdfAsync(id);
                return File(pdfBytes, "application/pdf", $"Damage_Report_{id}.pdf");
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating damage report for quality check {QualityCheckId}", id);
                return StatusCode(500, "An error occurred while generating damage report");
            }
        }
    }
}
