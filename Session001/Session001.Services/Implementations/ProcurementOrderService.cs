using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Session001.Data;
using Session001.Data.DTOs.Procurement;
using Session001.Data.Entities;
using Session001.Services.Interfaces;

namespace Session001.Services.Implementations
{
    public class ProcurementOrderService : IProcurementOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProcurementOrderService> _logger;

        public ProcurementOrderService(ApplicationDbContext context, ILogger<ProcurementOrderService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ProcurementOrderDto> CreateProcurementOrderAsync(CreateProcurementOrderDto dto, string? createdBy = null)
        {
            try
            {
                // Validate supplier exists
                var supplierExists = await _context.Suppliers.AnyAsync(s => s.SupplierID == dto.SupplierID);
                if (!supplierExists)
                {
                    throw new ArgumentException($"Supplier with ID {dto.SupplierID} not found");
                }

                // Check PO number uniqueness for supplier
                var poExists = await _context.ProcurementOrders
                    .AnyAsync(po => po.PONumber == dto.PONumber && po.SupplierID == dto.SupplierID);
                
                if (poExists)
                {
                    throw new ArgumentException($"PO Number {dto.PONumber} already exists for this supplier");
                }

                var procurementOrder = new ProcurementOrder
                {
                    PONumber = dto.PONumber,
                    SupplierID = dto.SupplierID,
                    OrderDate = dto.OrderDate,
                    ExpectedDeliveryDate = dto.ExpectedDeliveryDate,
                    Status = "Draft",
                    Currency = dto.Currency,
                    Notes = dto.Notes,
                    TotalAmount = 0, // Will be calculated from lines
                    CreatedDate = DateTime.UtcNow,
                    ModifiedDate = DateTime.UtcNow,
                    CreatedBy = createdBy,
                    ModifiedBy = createdBy,
                    rowguid = Guid.NewGuid()
                };

                _context.ProcurementOrders.Add(procurementOrder);
                await _context.SaveChangesAsync();

                // Add order lines
                decimal totalAmount = 0;
                foreach (var lineDto in dto.OrderLines)
                {
                    var lineTotal = lineDto.QuantityOrdered * lineDto.UnitPrice;
                    totalAmount += lineTotal;

                    var orderLine = new ProcurementOrderLine
                    {
                        ProcurementOrderID = procurementOrder.ProcurementOrderID,
                        LineNumber = lineDto.LineNumber,
                        ItemDescription = lineDto.ItemDescription,
                        Make = lineDto.Make,
                        Model = lineDto.Model,
                        SKU = lineDto.SKU,
                        QuantityOrdered = lineDto.QuantityOrdered,
                        QuantityReceived = 0,
                        UnitPrice = lineDto.UnitPrice,
                        LineTotal = lineTotal,
                        Notes = lineDto.Notes,
                        CreatedDate = DateTime.UtcNow,
                        ModifiedDate = DateTime.UtcNow
                    };

                    _context.ProcurementOrderLines.Add(orderLine);
                }

                procurementOrder.TotalAmount = totalAmount;
                procurementOrder.BaseCurrencyTotal = totalAmount; // Simplified - should convert currency

                await _context.SaveChangesAsync();

                _logger.LogInformation("Procurement order {PONumber} created successfully", dto.PONumber);

                return await GetProcurementOrderByIdAsync(procurementOrder.ProcurementOrderID) 
                    ?? throw new Exception("Failed to retrieve created procurement order");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating procurement order {PONumber}", dto.PONumber);
                throw;
            }
        }

        public async Task<ProcurementOrderDto?> GetProcurementOrderByIdAsync(int procurementOrderId)
        {
            try
            {
                return await _context.ProcurementOrders
                    .Include(po => po.Supplier)
                    .Include(po => po.OrderLines)
                    .Where(po => po.ProcurementOrderID == procurementOrderId)
                    .Select(po => new ProcurementOrderDto
                    {
                        ProcurementOrderID = po.ProcurementOrderID,
                        PONumber = po.PONumber,
                        SupplierID = po.SupplierID,
                        SupplierName = po.Supplier.SupplierName,
                        OrderDate = po.OrderDate,
                        ExpectedDeliveryDate = po.ExpectedDeliveryDate,
                        ActualDeliveryDate = po.ActualDeliveryDate,
                        Status = po.Status,
                        TotalAmount = po.TotalAmount,
                        Currency = po.Currency,
                        Notes = po.Notes,
                        OrderLines = po.OrderLines.Select(ol => new ProcurementOrderLineDto
                        {
                            ProcurementOrderLineID = ol.ProcurementOrderLineID,
                            LineNumber = ol.LineNumber,
                            ItemDescription = ol.ItemDescription,
                            Make = ol.Make,
                            Model = ol.Model,
                            QuantityOrdered = ol.QuantityOrdered,
                            QuantityReceived = ol.QuantityReceived,
                            UnitPrice = ol.UnitPrice,
                            LineTotal = ol.LineTotal
                        }).ToList()
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving procurement order {ProcurementOrderId}", procurementOrderId);
                throw;
            }
        }

        public async Task<ProcurementOrderDto?> GetProcurementOrderByPONumberAsync(string poNumber, int supplierId)
        {
            try
            {
                var procurementOrder = await _context.ProcurementOrders
                    .Include(po => po.Supplier)
                    .Include(po => po.OrderLines)
                    .FirstOrDefaultAsync(po => po.PONumber == poNumber && po.SupplierID == supplierId);

                if (procurementOrder == null)
                {
                    return null;
                }

                return await GetProcurementOrderByIdAsync(procurementOrder.ProcurementOrderID);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving procurement order by PO number {PONumber}", poNumber);
                throw;
            }
        }

        public async Task<PagedResult<ProcurementOrderDto>> GetProcurementOrdersAsync(
            int pageNumber = 1,
            int pageSize = 20,
            string? status = null,
            int? supplierId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            try
            {
                if (pageNumber < 1) pageNumber = 1;
                if (pageSize < 1 || pageSize > 100) pageSize = 20;

                var query = _context.ProcurementOrders
                    .Include(po => po.Supplier)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(status))
                {
                    query = query.Where(po => po.Status == status);
                }

                if (supplierId.HasValue)
                {
                    query = query.Where(po => po.SupplierID == supplierId.Value);
                }

                if (fromDate.HasValue)
                {
                    query = query.Where(po => po.OrderDate >= fromDate.Value);
                }

                if (toDate.HasValue)
                {
                    query = query.Where(po => po.OrderDate <= toDate.Value);
                }

                var totalCount = await query.CountAsync();

                var orders = await query
                    .OrderByDescending(po => po.OrderDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(po => new ProcurementOrderDto
                    {
                        ProcurementOrderID = po.ProcurementOrderID,
                        PONumber = po.PONumber,
                        SupplierID = po.SupplierID,
                        SupplierName = po.Supplier.SupplierName,
                        OrderDate = po.OrderDate,
                        ExpectedDeliveryDate = po.ExpectedDeliveryDate,
                        Status = po.Status,
                        TotalAmount = po.TotalAmount,
                        Currency = po.Currency
                    })
                    .ToListAsync();

                return new PagedResult<ProcurementOrderDto>
                {
                    Items = orders,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving procurement orders");
                throw;
            }
        }

        public async Task<ProcurementOrderDto> UpdateOrderStatusAsync(int procurementOrderId, string status, string? modifiedBy = null)
        {
            try
            {
                var order = await _context.ProcurementOrders.FindAsync(procurementOrderId);
                if (order == null)
                {
                    throw new ArgumentException($"Procurement order with ID {procurementOrderId} not found");
                }

                order.Status = status;
                order.ModifiedDate = DateTime.UtcNow;
                order.ModifiedBy = modifiedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Procurement order {PONumber} status updated to {Status}", order.PONumber, status);

                return await GetProcurementOrderByIdAsync(procurementOrderId) 
                    ?? throw new Exception("Failed to retrieve updated procurement order");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating procurement order status {ProcurementOrderId}", procurementOrderId);
                throw;
            }
        }

        public async Task<bool> ValidatePOLineForReceivingAsync(string poNumber, int lineNumber, int quantityToReceive)
        {
            try
            {
                var orderLine = await _context.ProcurementOrderLines
                    .Include(ol => ol.ProcurementOrder)
                    .FirstOrDefaultAsync(ol => ol.ProcurementOrder.PONumber == poNumber && ol.LineNumber == lineNumber);

                if (orderLine == null)
                {
                    return false;
                }

                var remainingQuantity = orderLine.QuantityOrdered - orderLine.QuantityReceived;
                return quantityToReceive <= remainingQuantity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating PO line for receiving");
                throw;
            }
        }
    }
}
