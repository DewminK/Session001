using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Session001.Data;
using Session001.Data.DTOs.Procurement;
using Session001.Data.Entities;
using Session001.Services.Interfaces;

namespace Session001.Services.Implementations
{
    public class ToolService : IToolService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ToolService> _logger;

        public ToolService(ApplicationDbContext context, ILogger<ToolService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // P1-S01: Create Tool Profile
        public async Task<ToolDto> CreateToolAsync(CreateToolDto dto, string? createdBy = null)
        {
            try
            {
                // Validate supplier if provided
                if (dto.SupplierID.HasValue)
                {
                    var supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierID == dto.SupplierID.Value);
                    if (!supplierExists)
                    {
                        throw new ArgumentException($"Supplier with ID {dto.SupplierID} not found");
                    }
                }

                var tool = new Tool
                {
                    Name = dto.Name,
                    Make = dto.Make,
                    Model = dto.Model,
                    SKU = dto.SKU,
                    Category = dto.Category,
                    Description = dto.Description,
                    SupplierID = dto.SupplierID,
                    WarrantyProvider = dto.WarrantyProvider,
                    WarrantyStartDate = dto.WarrantyStartDate,
                    WarrantyEndDate = dto.WarrantyEndDate,
                    Status = "Received",
                    IsActive = true,
                    IsAvailableForUse = false,
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy,
                    rowguid = Guid.NewGuid()
                };

                _context.Tools.Add(tool);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Tool {ToolId} created successfully", tool.ToolID);

                return await GetToolByIdAsync(tool.ToolID) ?? throw new Exception("Failed to retrieve created tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating tool");
                throw;
            }
        }

        // P1-S02: Record Procurement Details
        public async Task<ToolDto> RecordProcurementAsync(RecordProcurementDto dto, string? modifiedBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(dto.ToolID);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {dto.ToolID} not found");
                }

                // Validate procurement date not in future
                if (dto.ProcurementDate > DateTime.UtcNow)
                {
                    throw new ArgumentException("Procurement date cannot be in the future");
                }

                // Validate supplier exists
                var supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierID == dto.SupplierID);
                if (!supplierExists)
                {
                    throw new ArgumentException($"Supplier with ID {dto.SupplierID} not found");
                }

                // Check PO number uniqueness for supplier
                if (dto.ProcurementOrderID.HasValue)
                {
                    var poExists = await _context.ProcurementOrders
                        .AnyAsync(po => po.ProcurementOrderID == dto.ProcurementOrderID.Value);
                    
                    if (!poExists)
                    {
                        throw new ArgumentException($"Procurement Order with ID {dto.ProcurementOrderID} not found");
                    }
                }

                tool.SupplierID = dto.SupplierID;
                tool.ProcurementOrderID = dto.ProcurementOrderID;
                tool.ProcurementDate = dto.ProcurementDate;
                tool.UnitCost = dto.UnitCost;
                tool.Currency = dto.Currency;
                tool.BaseCurrencyValue = dto.BaseCurrencyValue ?? dto.UnitCost;
                tool.CurrentBookValue = dto.UnitCost;
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Procurement details recorded for tool {ToolId}", tool.ToolID);

                return await GetToolByIdAsync(tool.ToolID) ?? throw new Exception("Failed to retrieve updated tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording procurement details for tool {ToolId}", dto.ToolID);
                throw;
            }
        }

        // P1-S03: Receive Tool
        public async Task<ToolDto> ReceiveToolAsync(ReceiveToolDto dto, string? modifiedBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(dto.ToolID);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {dto.ToolID} not found");
                }

                // Update status to indicate received and pending QC
                tool.Status = "Received-Pending-QC";
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Tool {ToolId} marked as received", tool.ToolID);

                return await GetToolByIdAsync(tool.ToolID) ?? throw new Exception("Failed to retrieve updated tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error receiving tool {ToolId}", dto.ToolID);
                throw;
            }
        }

        // P1-S05: Generate Tool UID and QR Code
        public async Task<ToolDto> GenerateToolUIDAsync(int toolId, string? modifiedBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(toolId);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {toolId} not found");
                }

                // Generate unique UID
                tool.ToolUID = $"TOOL-{tool.ToolID:D8}-{Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()}";
                tool.QRCodeData = $"TOOL:{tool.ToolUID}";
                tool.BarcodeData = tool.ToolUID;
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("UID generated for tool {ToolId}: {ToolUID}", tool.ToolID, tool.ToolUID);

                return await GetToolByIdAsync(tool.ToolID) ?? throw new Exception("Failed to retrieve updated tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating UID for tool {ToolId}", toolId);
                throw;
            }
        }

        // P1-S06: Return to Supplier
        public async Task<ToolDto> ReturnToSupplierAsync(SupplierReturnDto dto, string? modifiedBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(dto.ToolID);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {dto.ToolID} not found");
                }

                // Validate tool is in QC-Failed status
                if (tool.Status != "QC-Failed")
                {
                    throw new InvalidOperationException("Only tools with QC-Failed status can be returned to supplier");
                }

                tool.Status = "Returning-To-Supplier";
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = modifiedBy;

                // Create movement record
                var movement = new ToolMovement
                {
                    ToolID = dto.ToolID,
                    MovementType = "Return-Supplier",
                    MovementDate = dto.ReturnDate,
                    FromLocation = tool.StorageBin ?? "Warehouse",
                    ToLocation = "Supplier",
                    Notes = $"RMA: {dto.RMANumber} - {dto.ReturnReason}",
                    ReferenceNumber = dto.RMANumber,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = modifiedBy,
                    rowguid = Guid.NewGuid()
                };

                _context.ToolMovements.Add(movement);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Tool {ToolId} marked for return to supplier with RMA {RMANumber}", tool.ToolID, dto.RMANumber);

                return await GetToolByIdAsync(tool.ToolID) ?? throw new Exception("Failed to retrieve updated tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error returning tool {ToolId} to supplier", dto.ToolID);
                throw;
            }
        }

        // P1-S07: Set Pricing
        public async Task<PricingHistoryDto> SetPricingAsync(SetPricingDto dto, string? createdBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(dto.ToolID);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {dto.ToolID} not found");
                }

                // Validate effective date not before procurement date
                if (tool.ProcurementDate.HasValue && dto.EffectiveDate < tool.ProcurementDate.Value)
                {
                    throw new ArgumentException("Effective date cannot precede procurement date");
                }

                // Validate at least one rate is provided
                if (!dto.DailyRate.HasValue && !dto.WeeklyRate.HasValue && !dto.MonthlyRate.HasValue)
                {
                    throw new ArgumentException("At least one rental rate must be provided");
                }

                // Deactivate previous pricing
                var previousPricing = await _context.ToolPricingHistory
                    .Where(p => p.ToolID == dto.ToolID && p.IsActive)
                    .ToListAsync();

                foreach (var pricing in previousPricing)
                {
                    pricing.IsActive = false;
                    pricing.EndDate = dto.EffectiveDate;
                }

                // Create new pricing record
                var pricingHistory = new ToolPricingHistory
                {
                    ToolID = dto.ToolID,
                    EffectiveDate = dto.EffectiveDate,
                    PricingModel = dto.PricingModel,
                    DailyRate = dto.DailyRate,
                    WeeklyRate = dto.WeeklyRate,
                    MonthlyRate = dto.MonthlyRate,
                    DepositAmount = dto.DepositAmount,
                    DiscountPercentage = dto.DiscountPercentage,
                    Notes = dto.Notes,
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = createdBy
                };

                _context.ToolPricingHistory.Add(pricingHistory);

                // Update tool pricing
                tool.DailyRentalRate = dto.DailyRate;
                tool.WeeklyRentalRate = dto.WeeklyRate;
                tool.MonthlyRentalRate = dto.MonthlyRate;
                tool.DepositAmount = dto.DepositAmount;
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = createdBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Pricing set for tool {ToolId} effective {EffectiveDate}", tool.ToolID, dto.EffectiveDate);

                return new PricingHistoryDto
                {
                    PricingHistoryID = pricingHistory.PricingHistoryID,
                    ToolID = pricingHistory.ToolID,
                    EffectiveDate = pricingHistory.EffectiveDate,
                    PricingModel = pricingHistory.PricingModel,
                    DailyRate = pricingHistory.DailyRate,
                    WeeklyRate = pricingHistory.WeeklyRate,
                    MonthlyRate = pricingHistory.MonthlyRate,
                    DepositAmount = pricingHistory.DepositAmount,
                    DiscountPercentage = pricingHistory.DiscountPercentage,
                    IsActive = pricingHistory.IsActive,
                    CreatedDate = pricingHistory.CreatedDate,
                    CreatedBy = pricingHistory.CreatedBy
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting pricing for tool {ToolId}", dto.ToolID);
                throw;
            }
        }

        // P1-S08: Set Depreciation
        public async Task<ToolDto> SetDepreciationAsync(SetDepreciationDto dto, string? modifiedBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(dto.ToolID);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {dto.ToolID} not found");
                }

                if (!tool.UnitCost.HasValue)
                {
                    throw new InvalidOperationException("Cannot set depreciation - tool unit cost not recorded");
                }

                tool.DepreciationMethod = dto.DepreciationMethod;
                tool.UsefulLifeMonths = dto.UsefulLifeMonths;
                tool.SalvageValue = dto.SalvageValue ?? 0;
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = modifiedBy;

                // Calculate current book value (straight-line method)
                if (tool.ProcurementDate.HasValue)
                {
                    var monthsElapsed = (DateTime.UtcNow.Year - tool.ProcurementDate.Value.Year) * 12 
                        + DateTime.UtcNow.Month - tool.ProcurementDate.Value.Month;
                    
                    if (monthsElapsed > 0 && monthsElapsed < dto.UsefulLifeMonths)
                    {
                        var depreciableAmount = tool.UnitCost.Value - tool.SalvageValue;
                        var monthlyDepreciation = depreciableAmount / dto.UsefulLifeMonths;
                        tool.CurrentBookValue = tool.UnitCost.Value - (monthlyDepreciation * monthsElapsed);
                    }
                    else if (monthsElapsed >= dto.UsefulLifeMonths)
                    {
                        tool.CurrentBookValue = tool.SalvageValue;
                    }
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("Depreciation configured for tool {ToolId}", tool.ToolID);

                return await GetToolByIdAsync(tool.ToolID) ?? throw new Exception("Failed to retrieve updated tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting depreciation for tool {ToolId}", dto.ToolID);
                throw;
            }
        }

        public async Task<DepreciationScheduleDto> GetDepreciationScheduleAsync(int toolId)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(toolId);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {toolId} not found");
                }

                if (!tool.UnitCost.HasValue || !tool.UsefulLifeMonths.HasValue)
                {
                    throw new InvalidOperationException("Tool depreciation not configured");
                }

                var depreciableAmount = tool.UnitCost.Value - (tool.SalvageValue ?? 0);
                var monthlyDepreciation = depreciableAmount / tool.UsefulLifeMonths.Value;

                var schedule = new DepreciationScheduleDto
                {
                    ToolID = toolId,
                    InitialCost = tool.UnitCost.Value,
                    SalvageValue = tool.SalvageValue ?? 0,
                    UsefulLifeMonths = tool.UsefulLifeMonths.Value,
                    MonthlyDepreciation = monthlyDepreciation,
                    Schedule = new List<DepreciationPeriodDto>()
                };

                var startDate = tool.ProcurementDate ?? DateTime.UtcNow;

                for (int month = 0; month <= tool.UsefulLifeMonths.Value; month++)
                {
                    var accumulatedDepreciation = monthlyDepreciation * month;
                    var bookValue = tool.UnitCost.Value - accumulatedDepreciation;

                    schedule.Schedule.Add(new DepreciationPeriodDto
                    {
                        Month = month,
                        Date = startDate.AddMonths(month),
                        DepreciationAmount = month == 0 ? 0 : monthlyDepreciation,
                        AccumulatedDepreciation = accumulatedDepreciation,
                        BookValue = Math.Max(bookValue, tool.SalvageValue ?? 0)
                    });
                }

                return schedule;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating depreciation schedule for tool {ToolId}", toolId);
                throw;
            }
        }

        // P1-S09: Assign Storage Location
        public async Task<ToolDto> AssignLocationAsync(AssignLocationDto dto, string? modifiedBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(dto.ToolID);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {dto.ToolID} not found");
                }

                tool.StorageBin = dto.StorageBin;
                tool.StorageRack = dto.StorageRack;
                tool.StorageZone = dto.StorageZone;
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Storage location assigned for tool {ToolId}: {Bin}/{Rack}/{Zone}", 
                    tool.ToolID, dto.StorageBin, dto.StorageRack, dto.StorageZone);

                return await GetToolByIdAsync(tool.ToolID) ?? throw new Exception("Failed to retrieve updated tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning location for tool {ToolId}", dto.ToolID);
                throw;
            }
        }

        // P1-S10: Mark Ready for Use
        public async Task<ToolDto> MarkReadyForUseAsync(int toolId, string? modifiedBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(toolId);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {toolId} not found");
                }

                // Validate prerequisites
                if (tool.Status != "QC-Passed")
                {
                    throw new InvalidOperationException("Tool must pass QC before marking ready for use");
                }

                if (string.IsNullOrEmpty(tool.ToolUID))
                {
                    throw new InvalidOperationException("Tool must have a UID assigned");
                }

                if (string.IsNullOrEmpty(tool.StorageBin))
                {
                    throw new InvalidOperationException("Tool must have a storage location assigned");
                }

                tool.Status = "Ready";
                tool.IsAvailableForUse = true;
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Tool {ToolId} marked as ready for use", tool.ToolID);

                return await GetToolByIdAsync(tool.ToolID) ?? throw new Exception("Failed to retrieve updated tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking tool {ToolId} as ready", toolId);
                throw;
            }
        }

        // Get Tool by ID
        public async Task<ToolDto?> GetToolByIdAsync(int toolId)
        {
            try
            {
                var tool = await _context.Tools
                    .Include(t => t.Supplier)
                    .Where(t => t.ToolID == toolId)
                    .Select(t => new ToolDto
                    {
                        ToolID = t.ToolID,
                        ToolUID = t.ToolUID,
                        Name = t.Name,
                        Make = t.Make,
                        Model = t.Model,
                        SKU = t.SKU,
                        Category = t.Category,
                        Description = t.Description,
                        Status = t.Status,
                        ConditionGrade = t.ConditionGrade,
                        IsActive = t.IsActive,
                        IsAvailableForUse = t.IsAvailableForUse,
                        SupplierID = t.SupplierID,
                        SupplierName = t.Supplier != null ? t.Supplier.SupplierName : null,
                        ProcurementDate = t.ProcurementDate,
                        UnitCost = t.UnitCost,
                        Currency = t.Currency,
                        DailyRentalRate = t.DailyRentalRate,
                        WeeklyRentalRate = t.WeeklyRentalRate,
                        MonthlyRentalRate = t.MonthlyRentalRate,
                        DepositAmount = t.DepositAmount,
                        DepreciationMethod = t.DepreciationMethod,
                        UsefulLifeMonths = t.UsefulLifeMonths,
                        CurrentBookValue = t.CurrentBookValue,
                        StorageBin = t.StorageBin,
                        StorageRack = t.StorageRack,
                        StorageZone = t.StorageZone,
                        QRCodeData = t.QRCodeData,
                        CreatedDate = t.CreatedDate,
                        ModifiedDate = t.ModifiedDate,
                        CreatedBy = t.CreatedBy
                    })
                    .FirstOrDefaultAsync();

                return tool;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tool {ToolId}", toolId);
                throw;
            }
        }

        // Get Tool by UID
        public async Task<ToolDto?> GetToolByUIDAsync(string toolUID)
        {
            try
            {
                var tool = await _context.Tools
                    .Include(t => t.Supplier)
                    .Where(t => t.ToolUID == toolUID)
                    .Select(t => new ToolDto
                    {
                        ToolID = t.ToolID,
                        ToolUID = t.ToolUID,
                        Name = t.Name,
                        Make = t.Make,
                        Model = t.Model,
                        Category = t.Category,
                        Status = t.Status,
                        SupplierName = t.Supplier != null ? t.Supplier.SupplierName : null,
                        StorageBin = t.StorageBin,
                        IsAvailableForUse = t.IsAvailableForUse
                    })
                    .FirstOrDefaultAsync();

                return tool;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tool by UID {ToolUID}", toolUID);
                throw;
            }
        }

        // Get Tools with Pagination
        public async Task<PagedResult<ToolDto>> GetToolsAsync(
            int pageNumber = 1, 
            int pageSize = 20, 
            string? searchTerm = null, 
            string? status = null, 
            string? category = null)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 20;

                var query = _context.Tools.Include(t => t.Supplier).AsQueryable();

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    query = query.Where(t => 
                        t.Name.Contains(searchTerm) || 
                        t.ToolUID.Contains(searchTerm) ||
                        t.Make.Contains(searchTerm) ||
                        t.Model.Contains(searchTerm) ||
                        (t.SKU != null && t.SKU.Contains(searchTerm)));
                }

                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(t => t.Status == status);
                }

                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(t => t.Category == category);
                }

                var totalCount = await query.CountAsync();

                var tools = await query
                    .OrderByDescending(t => t.CreatedDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(t => new ToolDto
                    {
                        ToolID = t.ToolID,
                        ToolUID = t.ToolUID,
                        Name = t.Name,
                        Make = t.Make,
                        Model = t.Model,
                        Category = t.Category,
                        Status = t.Status,
                        ConditionGrade = t.ConditionGrade,
                        IsActive = t.IsActive,
                        IsAvailableForUse = t.IsAvailableForUse,
                        SupplierName = t.Supplier != null ? t.Supplier.SupplierName : null,
                        ProcurementDate = t.ProcurementDate,
                        UnitCost = t.UnitCost,
                        Currency = t.Currency,
                        StorageBin = t.StorageBin,
                        CreatedDate = t.CreatedDate,
                        ModifiedDate = t.ModifiedDate
                    })
                    .ToListAsync();

                return new PagedResult<ToolDto>
                {
                    Items = tools,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tools");
                throw;
            }
        }

        // Update Tool
        public async Task<ToolDto> UpdateToolAsync(int toolId, CreateToolDto dto, string? modifiedBy = null)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(toolId);
                if (tool == null)
                {
                    throw new ArgumentException($"Tool with ID {toolId} not found");
                }

                tool.Name = dto.Name;
                tool.Make = dto.Make;
                tool.Model = dto.Model;
                tool.SKU = dto.SKU;
                tool.Category = dto.Category;
                tool.Description = dto.Description;
                tool.SupplierID = dto.SupplierID;
                tool.WarrantyProvider = dto.WarrantyProvider;
                tool.WarrantyStartDate = dto.WarrantyStartDate;
                tool.WarrantyEndDate = dto.WarrantyEndDate;
                tool.ModifiedDate = DateTime.UtcNow;
                tool.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Tool {ToolId} updated successfully", toolId);

                return await GetToolByIdAsync(toolId) ?? throw new Exception("Failed to retrieve updated tool");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating tool {ToolId}", toolId);
                throw;
            }
        }

        // Delete Tool
        public async Task<bool> DeleteToolAsync(int toolId)
        {
            try
            {
                var tool = await _context.Tools.FindAsync(toolId);
                if (tool == null)
                {
                    return false;
                }

                tool.IsActive = false;
                tool.ModifiedDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Tool {ToolId} marked as inactive", toolId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting tool {ToolId}", toolId);
                throw;
            }
        }

        // Tool Exists
        public async Task<bool> ToolExistsAsync(int toolId)
        {
            return await _context.Tools.AnyAsync(t => t.ToolID == toolId && t.IsActive);
        }

        // Get Pricing History
        public async Task<List<PricingHistoryDto>> GetPricingHistoryAsync(int toolId)
        {
            try
            {
                return await _context.ToolPricingHistory
                    .Where(p => p.ToolID == toolId)
                    .OrderByDescending(p => p.EffectiveDate)
                    .Select(p => new PricingHistoryDto
                    {
                        PricingHistoryID = p.PricingHistoryID,
                        ToolID = p.ToolID,
                        EffectiveDate = p.EffectiveDate,
                        PricingModel = p.PricingModel,
                        DailyRate = p.DailyRate,
                        WeeklyRate = p.WeeklyRate,
                        MonthlyRate = p.MonthlyRate,
                        DepositAmount = p.DepositAmount,
                        DiscountPercentage = p.DiscountPercentage,
                        IsActive = p.IsActive,
                        CreatedDate = p.CreatedDate,
                        CreatedBy = p.CreatedBy
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving pricing history for tool {ToolId}", toolId);
                throw;
            }
        }

        // Generate QR Code (Placeholder - implement with QR library)
        public async Task<string> GenerateQRCodeAsync(int toolId)
        {
            var tool = await _context.Tools.FindAsync(toolId);
            if (tool == null)
            {
                throw new ArgumentException($"Tool with ID {toolId} not found");
            }

            // Return QR code data - implement actual QR generation with a library like QRCoder
            return tool.QRCodeData ?? $"TOOL:{tool.ToolUID}";
        }
    }
}
