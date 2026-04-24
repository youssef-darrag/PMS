using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PMS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    SupplierId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentTerms = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<decimal>(type: "decimal(3,2)", nullable: true),
                    DeliveryTime = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.SupplierId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    LastLogin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Shift = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShiftStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShiftEnd = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Barcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActiveIngredient = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false),
                    MinStock = table.Column<int>(type: "int", nullable: false),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierId");
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                columns: table => new
                {
                    SaleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SaleDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.SaleId);
                    table.ForeignKey(
                        name: "FK_Sales_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Alerts",
                columns: table => new
                {
                    AlertId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: true),
                    AlertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Resolved = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alerts", x => x.AlertId);
                    table.ForeignKey(
                        name: "FK_Alerts_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DamageRecords",
                columns: table => new
                {
                    DamageRecordId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    DamageDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReportedByUserId = table.Column<int>(type: "int", nullable: false),
                    ApprovedByUserId = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DamageRecords", x => x.DamageRecordId);
                    table.ForeignKey(
                        name: "FK_DamageRecords_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DamageRecords_Users_ApprovedByUserId",
                        column: x => x.ApprovedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DamageRecords_Users_ReportedByUserId",
                        column: x => x.ReportedByUserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryOrders",
                columns: table => new
                {
                    DeliveryOrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaleId = table.Column<int>(type: "int", nullable: false),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeliveryPersonId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryOrders", x => x.DeliveryOrderId);
                    table.ForeignKey(
                        name: "FK_DeliveryOrders_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "SaleId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeliveryOrders_Users_DeliveryPersonId",
                        column: x => x.DeliveryPersonId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "SaleItems",
                columns: table => new
                {
                    SaleItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaleId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleItems", x => x.SaleItemId);
                    table.ForeignKey(
                        name: "FK_SaleItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SaleItems_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "SaleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "SupplierId", "Address", "ContactPerson", "DeliveryTime", "Email", "Name", "PaymentTerms", "Phone", "Rating" },
                values: new object[,]
                {
                    { 1, null, "علي", "2-3 أيام", "hekma@example.com", "شركة الحكمة", null, "0100000001", 4.5m },
                    { 2, null, "مها", "3-4 أيام", "sigma@example.com", "شركة سيجما", null, "0100000002", 4.2m },
                    { 3, null, "عادل", "أسبوع", "nile@example.com", "شركة النيل", null, "0100000003", 3.9m }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "LastLogin", "PasswordHash", "Role", "Shift", "ShiftEnd", "ShiftStart", "Username" },
                values: new object[,]
                {
                    { 1, "أحمد مدير", true, null, "123", "Manager", null, null, null, "manager" },
                    { 2, "سارة صيدلي", true, null, "123", "Pharmacist", null, null, null, "pharmacist" },
                    { 3, "خالد مندوب", true, null, "123", "Delivery", null, null, null, "delivery" },
                    { 4, "محمد نظافة", true, null, "123", "Cleaner", null, null, null, "cleaner" },
                    { 5, "ليلى صيدلي", true, null, "123", "Pharmacist", null, null, null, "pharmacist2" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "ActiveIngredient", "Barcode", "Category", "ExpirationDate", "MinStock", "Name", "Price", "Stock", "SupplierId" },
                values: new object[,]
                {
                    { 1, "باراسيتامول", null, null, new DateTime(2026, 7, 24, 2, 36, 36, 892, DateTimeKind.Local).AddTicks(2520), 10, "بنادول", 5.0m, 50, 1 },
                    { 2, "باراسيتامول", null, null, new DateTime(2026, 9, 24, 2, 36, 36, 894, DateTimeKind.Local).AddTicks(6173), 10, "أدول", 4.5m, 0, 2 },
                    { 3, "ايبوبروفين", null, null, new DateTime(2026, 5, 19, 2, 36, 36, 894, DateTimeKind.Local).AddTicks(6206), 5, "بروفين", 8.0m, 20, 1 },
                    { 4, "دروتافيرين", null, null, new DateTime(2026, 6, 24, 2, 36, 36, 894, DateTimeKind.Local).AddTicks(6224), 15, "سبازمو-دجستين", 12.0m, 8, 2 },
                    { 5, "سيتريزين", null, null, new DateTime(2026, 10, 24, 2, 36, 36, 894, DateTimeKind.Local).AddTicks(6227), 20, "سيتال", 7.5m, 100, 3 },
                    { 6, "باراسيتامول", null, null, new DateTime(2026, 5, 24, 2, 36, 36, 894, DateTimeKind.Local).AddTicks(6230), 10, "فيفادول", 6.0m, 3, 1 },
                    { 7, "أموكسيسيلين", null, null, new DateTime(2026, 5, 4, 2, 36, 36, 894, DateTimeKind.Local).AddTicks(6249), 20, "أموكسيسيلين", 15.0m, 45, 2 }
                });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "SaleId", "CustomerName", "InvoiceNumber", "PaymentMethod", "SaleDate", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, "محمد عميل", "INV-1001", "Cash", new DateTime(2026, 4, 19, 2, 36, 36, 894, DateTimeKind.Local).AddTicks(9765), 25.0m, 2 },
                    { 2, "نورا", "INV-1002", "Card", new DateTime(2026, 4, 21, 2, 36, 36, 895, DateTimeKind.Local).AddTicks(555), 12.0m, 5 },
                    { 3, "يوسف", "INV-1003", "Digital", new DateTime(2026, 4, 23, 2, 36, 36, 895, DateTimeKind.Local).AddTicks(566), 30.0m, 1 }
                });

            migrationBuilder.InsertData(
                table: "Alerts",
                columns: new[] { "AlertId", "AlertDate", "Message", "Priority", "ProductId", "Resolved", "Type" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 24, 2, 36, 36, 896, DateTimeKind.Local).AddTicks(3921), "ينتهي صلاحية بروفين في 25 يوم", "Medium", 3, false, "Expiry" },
                    { 2, new DateTime(2026, 4, 24, 2, 36, 36, 896, DateTimeKind.Local).AddTicks(4692), "مخزون سبازمو-دجستين منخفض (8 فقط)", "High", 4, false, "LowStock" }
                });

            migrationBuilder.InsertData(
                table: "DamageRecords",
                columns: new[] { "DamageRecordId", "ApprovedByUserId", "DamageDate", "ProductId", "Quantity", "Reason", "ReportedByUserId", "Status" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2026, 4, 14, 2, 36, 36, 895, DateTimeKind.Local).AddTicks(9162), 2, 5, "منتهي الصلاحية", 4, "Approved" },
                    { 2, null, new DateTime(2026, 4, 22, 2, 36, 36, 896, DateTimeKind.Local).AddTicks(1138), 6, 2, "تغليف ممزق", 4, "Pending" }
                });

            migrationBuilder.InsertData(
                table: "DeliveryOrders",
                columns: new[] { "DeliveryOrderId", "CreatedDate", "CustomerAddress", "CustomerName", "CustomerPhone", "DeliveryPersonId", "SaleId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 19, 2, 36, 36, 895, DateTimeKind.Local).AddTicks(6459), "شارع النيل، القاهرة", "محمد عميل", "0111111111", 3, 1, "Delivered" },
                    { 2, new DateTime(2026, 4, 23, 2, 36, 36, 895, DateTimeKind.Local).AddTicks(7261), "مدينة نصر", "يوسف", "0222222222", 3, 3, "OutForDelivery" }
                });

            migrationBuilder.InsertData(
                table: "SaleItems",
                columns: new[] { "SaleItemId", "ProductId", "Quantity", "SaleId", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 3, 1, 5.0m },
                    { 2, 3, 1, 1, 8.0m },
                    { 3, 4, 1, 2, 12.0m },
                    { 4, 5, 4, 3, 7.5m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alerts_ProductId",
                table: "Alerts",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_DamageRecords_ApprovedByUserId",
                table: "DamageRecords",
                column: "ApprovedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DamageRecords_ProductId",
                table: "DamageRecords",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_DamageRecords_ReportedByUserId",
                table: "DamageRecords",
                column: "ReportedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryOrders_DeliveryPersonId",
                table: "DeliveryOrders",
                column: "DeliveryPersonId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryOrders_SaleId",
                table: "DeliveryOrders",
                column: "SaleId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_SupplierId",
                table: "Products",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_ProductId",
                table: "SaleItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_SaleId",
                table: "SaleItems",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_UserId",
                table: "Sales",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alerts");

            migrationBuilder.DropTable(
                name: "DamageRecords");

            migrationBuilder.DropTable(
                name: "DeliveryOrders");

            migrationBuilder.DropTable(
                name: "SaleItems");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Sales");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
