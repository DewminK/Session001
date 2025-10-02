using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Session001.Data;
using Session001.Data.DTOs.Procurement;
using Session001.Data.Entities;
using Session001.Services.Interfaces;
using System.Text.Json;

namespace Session001.Services.Implementations
{
    public class QualityCheckService : IQualityCheckService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<QualityCheckService> _logger;

        public QualityCheckService(ApplicationDbContext context, ILogger<QualityCheckService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // P1-S04: Perform Quality Check
        public async Task<QualityCheckResponseDto> PerformQualityCheckAsync(QualityCheckDto dto, string? inspector = null)
        {
            try
            {
                // Validate tool exists
                var tool = await _context.Tools.FindAsync(dto.ToolID);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {dto.ToolID} not found");
                }

                // Validate failure reason required if outcome is Fail
                if (dto.Outcome == "Fail" && string.IsNullOrEmpty(dto.FailureReason))
                {
                    throw new ArgumentException("Failure reason is required when outcome is Fail");
                }

                // Create quality check record
                var qualityCheck = new QualityCheck
                {
                    ToolID = dto.ToolID,
                    CheckType = dto.CheckType,
                    InspectionDate = DateTime.UtcNow,
                    Outcome = dto.Outcome,
                    ChecklistItems = dto.ChecklistItems,
                    FailureReason = dto.FailureReason,
                    Notes = dto.Notes,
                    InspectorName = dto.InspectorName ?? inspector,
                    InspectorID = inspector,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = inspector,
                    ModifiedBy = inspector,
                    rowguid = Guid.NewGuid()
                };

                // Serialize photo attachments if provided
                if (dto.PhotoAttachments != null && dto.PhotoAttachments.Any())
                {
                    qualityCheck.PhotoAttachments = JsonSerializer.Serialize(dto.PhotoAttachments);
                }

                _context.QualityChecks.Add(qualityCheck);

                // Update tool status based on QC outcome
                if (dto.Outcome == "Pass")
                {
                    tool.Status = "QC-Passed";
                }
                else if (dto.Outcome == "Fail")
                {
                    tool.Status = "QC-Failed";
                }

                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = inspector;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Quality check performed for tool {ToolId}, Outcome: {Outcome}", 
                    dto.ToolID, dto.Outcome);

                return await GetQualityCheckByIdAsync(qualityCheck.QualityCheckID) 
                    ?? throw new Exception("Failed to retrieve created quality check");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error performing quality check for tool {ToolId}", dto.ToolID);
                throw;
            }
        }

        // Get Quality Checks by Tool
        public async Task<List<QualityCheckResponseDto>> GetQualityChecksByToolAsync(int toolId)
        {
            try
            {
                var qualityChecks = await _context.QualityChecks
                    .Include(qc => qc.Tool)
                    .Where(qc => qc.ToolID == toolId)
                    .OrderByDescending(qc => qc.InspectionDate)
                    .Select(qc => new QualityCheckResponseDto
                    {
                        QualityCheckID = qc.QualityCheckID,
                        ToolID = qc.ToolID,
                        ToolName = qc.Tool.Name,
                        CheckType = qc.CheckType,
                        InspectionDate = qc.InspectionDate,
                        Outcome = qc.Outcome,
                        Severity = qc.Severity,
                        FailureReason = qc.FailureReason,
                        Notes = qc.Notes,
                        InspectorName = qc.InspectorName,
                        CreatedDate = qc.CreatedDate
                    })
                    .ToListAsync();

                // Deserialize photo attachments
                foreach (var qc in qualityChecks)
                {
                    var record = await _context.QualityChecks.FindAsync(qc.QualityCheckID);
                    if (record?.PhotoAttachments != null)
                    {
                        qc.PhotoAttachments = JsonSerializer.Deserialize<List<string>>(record.PhotoAttachments);
                    }
                }

                return qualityChecks;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quality checks for tool {ToolId}", toolId);
                throw;
            }
        }

        // Get Quality Check by ID
        public async Task<QualityCheckResponseDto?> GetQualityCheckByIdAsync(int qualityCheckId)
        {
            try
            {
                var qualityCheck = await _context.QualityChecks
                    .Include(qc => qc.Tool)
                    .Where(qc => qc.QualityCheckID == qualityCheckId)
                    .Select(qc => new QualityCheckResponseDto
                    {
                        QualityCheckID = qc.QualityCheckID,
                        ToolID = qc.ToolID,
                        ToolName = qc.Tool.Name,
                        CheckType = qc.CheckType,
                        InspectionDate = qc.InspectionDate,
                        Outcome = qc.Outcome,
                        Severity = qc.Severity,
                        FailureReason = qc.FailureReason,
                        Notes = qc.Notes,
                        InspectorName = qc.InspectorName,
                        CreatedDate = qc.CreatedDate
                    })
                    .FirstOrDefaultAsync();

                if (qualityCheck != null)
                {
                    var record = await _context.QualityChecks.FindAsync(qualityCheckId);
                    if (record?.PhotoAttachments != null)
                    {
                        qualityCheck.PhotoAttachments = JsonSerializer.Deserialize<List<string>>(record.PhotoAttachments);
                    }
                }

                return qualityCheck;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quality check {QualityCheckId}", qualityCheckId);
                throw;
            }
        }

        // Get Quality Checks with Pagination
        public async Task<PagedResult<QualityCheckResponseDto>> GetQualityChecksAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? checkType = null,
            string? outcome = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 20;

                var query = _context.QualityChecks.Include(qc => qc.Tool).AsQueryable();

                if (!string.IsNullOrEmpty(checkType))
                {
                    query = query.Where(qc => qc.CheckType == checkType);
                }

                if (!string.IsNullOrEmpty(outcome))
                {
                    query = query.Where(qc => qc.Outcome == outcome);
                }

                if (fromDate.HasValue)
                {
                    query = query.Where(qc => qc.InspectionDate >= fromDate.Value);
                }

                if (toDate.HasValue)
                {
                    query = query.Where(qc => qc.InspectionDate <= toDate.Value);
                }

                var totalCount = await query.CountAsync();

                var qualityChecks = await query
                    .OrderByDescending(qc => qc.InspectionDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(qc => new QualityCheckResponseDto
                    {
                        QualityCheckID = qc.QualityCheckID,
                        ToolID = qc.ToolID,
                        ToolName = qc.Tool.Name,
                        CheckType = qc.CheckType,
                        InspectionDate = qc.InspectionDate,
                        Outcome = qc.Outcome,
                        Severity = qc.Severity,
                        FailureReason = qc.FailureReason,
                        InspectorName = qc.InspectorName,
                        CreatedDate = qc.CreatedDate
                    })
                    .ToListAsync();

                return new PagedResult<QualityCheckResponseDto>
                {
                    Items = qualityChecks,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving quality checks");
                throw;
            }
        }

        // Generate Damage Report PDF (Placeholder - implement with PDF library)
        public async Task<byte[]> GenerateDamageReportPdfAsync(int qualityCheckId)
        {
            try
            {
                var qualityCheck = await _context.QualityChecks
                    .Include(qc => qc.Tool)
                    .FirstOrDefaultAsync(qc => qc.QualityCheckID == qualityCheckId);

                if (qualityCheck == null)
                {
                    throw new ArgumentException($"Quality check with ID {qualityCheckId} not found");
                }

                // Placeholder - implement actual PDF generation with a library like QuestPDF or iTextSharp
                var reportText = $@"
DAMAGE REPORT
=============

Quality Check ID: {qualityCheck.QualityCheckID}
Tool ID: {qualityCheck.ToolID}
Tool Name: {qualityCheck.Tool.Name}
Inspection Date: {qualityCheck.InspectionDate}
Inspector: {qualityCheck.InspectorName}
Outcome: {qualityCheck.Outcome}
Severity: {qualityCheck.Severity}

Failure Reason:
{qualityCheck.FailureReason}

Parts Affected:
{qualityCheck.PartsAffected}

Estimated Repair Cost: {qualityCheck.EstimatedRepairCost:C}

Notes:
{qualityCheck.Notes}
";

                return System.Text.Encoding.UTF8.GetBytes(reportText);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating damage report PDF for quality check {QualityCheckId}", qualityCheckId);
                throw;
            }
        }
    }
}
