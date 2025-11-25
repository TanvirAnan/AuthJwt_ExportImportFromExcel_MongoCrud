using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    NameEn = table.Column<string>(type: "text", nullable: false),
                    NameBn = table.Column<string>(type: "text", nullable: false),
                    Slug = table.Column<string>(type: "text", nullable: false),
                    Images = table.Column<string>(type: "text", nullable: true),
                    VideoUrl = table.Column<string>(type: "text", nullable: true),
                    Tags = table.Column<string>(type: "text", nullable: true),
                    HighlightEn = table.Column<string>(type: "text", nullable: true),
                    HighlightBn = table.Column<string>(type: "text", nullable: true),
                    DescriptionEn = table.Column<string>(type: "text", nullable: true),
                    DescriptionBn = table.Column<string>(type: "text", nullable: true),
                    BoxItems = table.Column<string>(type: "text", nullable: true),
                    WarrantyPolicyEn = table.Column<string>(type: "text", nullable: true),
                    WarrantyPolicyBn = table.Column<string>(type: "text", nullable: true),
                    WarrantyType = table.Column<int>(type: "integer", nullable: true),
                    WarrantyPeriod = table.Column<int>(type: "integer", nullable: true),
                    PackageWeightInKg = table.Column<decimal>(type: "numeric(18,3)", nullable: true),
                    PackageLengthInCm = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    PackageWidthInCm = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    PackageHeightInCm = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    ParentSku = table.Column<string>(type: "text", nullable: true),
                    ShopSKU = table.Column<string>(type: "text", nullable: true),
                    VariantName = table.Column<string>(type: "text", nullable: true),
                    ProductAttributes = table.Column<string>(type: "text", nullable: true),
                    SellerSKU = table.Column<string>(type: "text", nullable: true),
                    VariantImages = table.Column<string>(type: "text", nullable: true),
                    CurrentStockQty = table.Column<int>(type: "integer", nullable: true),
                    PriceMRP = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    SpecialPrice = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    SpecialStartDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    SpecialEndDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FreeItems = table.Column<string>(type: "text", nullable: true),
                    SellerId = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    ApprovalStatusId = table.Column<int>(type: "integer", nullable: false),
                    Brand = table.Column<string>(type: "text", nullable: true),
                    Unit = table.Column<string>(type: "text", nullable: true),
                    BrandId = table.Column<int>(type: "integer", nullable: true),
                    UnitId = table.Column<int>(type: "integer", nullable: true),
                    Thumbnail = table.Column<string>(type: "text", nullable: true),
                    StatusId = table.Column<int>(type: "integer", nullable: true),
                    LowStockQty = table.Column<int>(type: "integer", nullable: true),
                    Refundable = table.Column<bool>(type: "boolean", nullable: true),
                    MaxOrderQty = table.Column<int>(type: "integer", nullable: true),
                    MinOrderQty = table.Column<int>(type: "integer", nullable: true),
                    NumberOfOrder = table.Column<int>(type: "integer", nullable: true),
                    ShowStockQuantity = table.Column<bool>(type: "boolean", nullable: true),
                    ShowTextOnly = table.Column<bool>(type: "boolean", nullable: true),
                    IsInInventory = table.Column<bool>(type: "boolean", nullable: true),
                    VariantAttributeId1 = table.Column<int>(type: "integer", nullable: true),
                    VariantAttributeValue1 = table.Column<string>(type: "text", nullable: true),
                    VariantAttributeId2 = table.Column<int>(type: "integer", nullable: true),
                    VariantAttributeValue2 = table.Column<string>(type: "text", nullable: true),
                    InhouseQuantity = table.Column<int>(type: "integer", nullable: true),
                    InventoryQuantity = table.Column<int>(type: "integer", nullable: true),
                    TotalStockQuantity = table.Column<int>(type: "integer", nullable: true),
                    AdminRemarks = table.Column<string>(type: "text", nullable: true),
                    FreeShippingStartAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FreeShippingEndAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsFreeShippingApplied = table.Column<bool>(type: "boolean", nullable: true),
                    FreeShippingEligiblityAmount = table.Column<decimal>(type: "numeric", nullable: true),
                    IsInventorySeller = table.Column<bool>(type: "boolean", nullable: true),
                    SoldItemCount = table.Column<int>(type: "integer", nullable: true),
                    IsConsignment = table.Column<bool>(type: "boolean", nullable: true),
                    IsCartupFast = table.Column<bool>(type: "boolean", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastUpdatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    FirstName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    UserName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    Password = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    LastUpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    LastUpdatedBy = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Email", "FirstName", "LastName", "LastUpdatedAt", "LastUpdatedBy", "Password", "UserName" },
                values: new object[] { new Guid("11111111-1111-1111-1111-111111111111"), new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "sara@gmail.com", "Sara", "Rasoulian", new DateTimeOffset(new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new Guid("00000000-0000-0000-0000-000000000000"), "100000.ABEiM0RVZneImaq7zN3u/w==.HUT4eYVMXnd90ByCddWLHpducDiuKGD9gtadHS89YQs=", "sara" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                table: "Products",
                column: "Slug");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserName",
                table: "Users",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
