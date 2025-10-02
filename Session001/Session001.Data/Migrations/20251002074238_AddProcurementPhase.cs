using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Session001.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProcurementPhase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Inventory");

            migrationBuilder.CreateTable(
                name: "Supplier",
                schema: "Inventory",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SupplierCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TaxID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaymentTerms = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    rowguid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.SupplierID);
                });

            migrationBuilder.CreateTable(
                name: "ProcurementOrder",
                schema: "Inventory",
                columns: table => new
                {
                    ProcurementOrderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PONumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SupplierID = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpectedDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ActualDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    BaseCurrencyTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ShippingReference = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    rowguid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcurementOrder", x => x.ProcurementOrderID);
                    table.ForeignKey(
                        name: "FK_ProcurementOrder_Supplier_SupplierID",
                        column: x => x.SupplierID,
                        principalSchema: "Inventory",
                        principalTable: "Supplier",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProcurementOrderLine",
                schema: "Inventory",
                columns: table => new
                {
                    ProcurementOrderLineID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProcurementOrderID = table.Column<int>(type: "int", nullable: false),
                    LineNumber = table.Column<int>(type: "int", nullable: false),
                    ItemDescription = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Make = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    QuantityOrdered = table.Column<int>(type: "int", nullable: false),
                    QuantityReceived = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcurementOrderLine", x => x.ProcurementOrderLineID);
                    table.ForeignKey(
                        name: "FK_ProcurementOrderLine_ProcurementOrder_ProcurementOrderID",
                        column: x => x.ProcurementOrderID,
                        principalSchema: "Inventory",
                        principalTable: "ProcurementOrder",
                        principalColumn: "ProcurementOrderID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tool",
                schema: "Inventory",
                columns: table => new
                {
                    ToolID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToolUID = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Make = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SKU = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConditionGrade = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: true),
                    SupplierID = table.Column<int>(type: "int", nullable: true),
                    ProcurementOrderID = table.Column<int>(type: "int", nullable: true),
                    CurrentLocationID = table.Column<int>(type: "int", nullable: true),
                    ProcurementDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UnitCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    BaseCurrencyValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WarrantyStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WarrantyEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WarrantyProvider = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DailyRentalRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WeeklyRentalRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyRentalRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DepositAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DepreciationMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UsefulLifeMonths = table.Column<int>(type: "int", nullable: true),
                    CurrentBookValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SalvageValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StorageBin = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StorageRack = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    StorageZone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    QRCodeData = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BarcodeData = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsAvailableForUse = table.Column<bool>(type: "bit", nullable: false),
                    rowguid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tool", x => x.ToolID);
                    table.ForeignKey(
                        name: "FK_Tool_ProcurementOrder_ProcurementOrderID",
                        column: x => x.ProcurementOrderID,
                        principalSchema: "Inventory",
                        principalTable: "ProcurementOrder",
                        principalColumn: "ProcurementOrderID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Tool_Supplier_SupplierID",
                        column: x => x.SupplierID,
                        principalSchema: "Inventory",
                        principalTable: "Supplier",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "QualityCheck",
                schema: "Inventory",
                columns: table => new
                {
                    QualityCheckID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToolID = table.Column<int>(type: "int", nullable: false),
                    CheckType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Outcome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ChecklistItems = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FailureReason = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    PartsAffected = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EstimatedRepairCost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PhotoAttachments = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DocumentAttachments = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    InspectorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    InspectorID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ClientNotified = table.Column<bool>(type: "bit", nullable: false),
                    ClientNotificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    rowguid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualityCheck", x => x.QualityCheckID);
                    table.ForeignKey(
                        name: "FK_QualityCheck_Tool_ToolID",
                        column: x => x.ToolID,
                        principalSchema: "Inventory",
                        principalTable: "Tool",
                        principalColumn: "ToolID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToolMovement",
                schema: "Inventory",
                columns: table => new
                {
                    MovementID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToolID = table.Column<int>(type: "int", nullable: false),
                    MovementType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MovementDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FromLocation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ToLocation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FromLocationCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ToLocationCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(10,7)", nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(10,7)", nullable: true),
                    PerformedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PerformedByID = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProjectID = table.Column<int>(type: "int", nullable: true),
                    EmployeeID = table.Column<int>(type: "int", nullable: true),
                    rowguid = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToolMovement", x => x.MovementID);
                    table.ForeignKey(
                        name: "FK_ToolMovement_Tool_ToolID",
                        column: x => x.ToolID,
                        principalSchema: "Inventory",
                        principalTable: "Tool",
                        principalColumn: "ToolID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToolPricingHistory",
                schema: "Inventory",
                columns: table => new
                {
                    PricingHistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ToolID = table.Column<int>(type: "int", nullable: false),
                    EffectiveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PricingModel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DailyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    WeeklyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MonthlyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DepositAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DiscountPercentage = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToolPricingHistory", x => x.PricingHistoryID);
                    table.ForeignKey(
                        name: "FK_ToolPricingHistory_Tool_ToolID",
                        column: x => x.ToolID,
                        principalSchema: "Inventory",
                        principalTable: "Tool",
                        principalColumn: "ToolID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProcurementOrder_PONumber_SupplierID",
                schema: "Inventory",
                table: "ProcurementOrder",
                columns: new[] { "PONumber", "SupplierID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProcurementOrder_SupplierID",
                schema: "Inventory",
                table: "ProcurementOrder",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_ProcurementOrderLine_ProcurementOrderID",
                schema: "Inventory",
                table: "ProcurementOrderLine",
                column: "ProcurementOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_InspectionDate",
                schema: "Inventory",
                table: "QualityCheck",
                column: "InspectionDate");

            migrationBuilder.CreateIndex(
                name: "IX_QualityCheck_ToolID",
                schema: "Inventory",
                table: "QualityCheck",
                column: "ToolID");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_SupplierCode",
                schema: "Inventory",
                table: "Supplier",
                column: "SupplierCode",
                unique: true,
                filter: "[SupplierCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_SupplierName",
                schema: "Inventory",
                table: "Supplier",
                column: "SupplierName");

            migrationBuilder.CreateIndex(
                name: "IX_Tool_Category",
                schema: "Inventory",
                table: "Tool",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_Tool_Name",
                schema: "Inventory",
                table: "Tool",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Tool_ProcurementOrderID",
                schema: "Inventory",
                table: "Tool",
                column: "ProcurementOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_Tool_rowguid",
                schema: "Inventory",
                table: "Tool",
                column: "rowguid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tool_Status",
                schema: "Inventory",
                table: "Tool",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Tool_SupplierID",
                schema: "Inventory",
                table: "Tool",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_Tool_ToolUID",
                schema: "Inventory",
                table: "Tool",
                column: "ToolUID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToolMovement_MovementDate",
                schema: "Inventory",
                table: "ToolMovement",
                column: "MovementDate");

            migrationBuilder.CreateIndex(
                name: "IX_ToolMovement_ToolID",
                schema: "Inventory",
                table: "ToolMovement",
                column: "ToolID");

            migrationBuilder.CreateIndex(
                name: "IX_ToolPricingHistory_EffectiveDate",
                schema: "Inventory",
                table: "ToolPricingHistory",
                column: "EffectiveDate");

            migrationBuilder.CreateIndex(
                name: "IX_ToolPricingHistory_ToolID",
                schema: "Inventory",
                table: "ToolPricingHistory",
                column: "ToolID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProcurementOrderLine",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "QualityCheck",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ToolMovement",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ToolPricingHistory",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "Tool",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "ProcurementOrder",
                schema: "Inventory");

            migrationBuilder.DropTable(
                name: "Supplier",
                schema: "Inventory");
        }
    }
}
