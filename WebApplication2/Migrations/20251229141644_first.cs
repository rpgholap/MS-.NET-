using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication2.Migrations
{
    /// <inheritdoc />
    public partial class first : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MonthlyEntitlements",
                columns: table => new
                {
                    EntitlementId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    grain = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantityPerPerson = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonthlyEntitlements", x => x.EntitlementId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.UniqueConstraint("AK_Users_Email", x => x.Email);
                });

            migrationBuilder.CreateTable(
                name: "RationShops",
                columns: table => new
                {
                    ShopId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShopName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ShopkeeperId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RationShops", x => x.ShopId);
                    table.ForeignKey(
                        name: "FK_RationShops_Users_ShopkeeperId",
                        column: x => x.ShopkeeperId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RationCards",
                columns: table => new
                {
                    CardNumber = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    CitizenEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HeadOfFamilyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FamilyMemberCount = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ShopId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RationCards", x => x.CardNumber);
                    table.ForeignKey(
                        name: "FK_RationCards_RationShops_ShopId",
                        column: x => x.ShopId,
                        principalTable: "RationShops",
                        principalColumn: "ShopId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RationCards_Users_CitizenEmail",
                        column: x => x.CitizenEmail,
                        principalTable: "Users",
                        principalColumn: "Email",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RationShopStock",
                columns: table => new
                {
                    StockId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShopId = table.Column<int>(type: "int", nullable: false),
                    grain = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvailableStock = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RationShopStock", x => x.StockId);
                    table.ForeignKey(
                        name: "FK_RationShopStock_RationShops_ShopId",
                        column: x => x.ShopId,
                        principalTable: "RationShops",
                        principalColumn: "ShopId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StockAllocations",
                columns: table => new
                {
                    AllocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShopId = table.Column<int>(type: "int", nullable: false),
                    MonthYear = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    grain = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantityAllocated = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AllocatedBy = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AllocatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StockAllocations", x => x.AllocationId);
                    table.ForeignKey(
                        name: "FK_StockAllocations_RationShops_ShopId",
                        column: x => x.ShopId,
                        principalTable: "RationShops",
                        principalColumn: "ShopId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StockAllocations_Users_AllocatedBy",
                        column: x => x.AllocatedBy,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RationDistributionLogs",
                columns: table => new
                {
                    DistributionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CardNumber = table.Column<string>(type: "nvarchar(12)", nullable: false),
                    ShopId = table.Column<int>(type: "int", nullable: false),
                    grain = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    QuantityGiven = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DistributionMonth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DistributionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RationDistributionLogs", x => x.DistributionId);
                    table.ForeignKey(
                        name: "FK_RationDistributionLogs_RationCards_CardNumber",
                        column: x => x.CardNumber,
                        principalTable: "RationCards",
                        principalColumn: "CardNumber",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RationDistributionLogs_RationShops_ShopId",
                        column: x => x.ShopId,
                        principalTable: "RationShops",
                        principalColumn: "ShopId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RationCards_CardNumber",
                table: "RationCards",
                column: "CardNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RationCards_CitizenEmail",
                table: "RationCards",
                column: "CitizenEmail");

            migrationBuilder.CreateIndex(
                name: "IX_RationCards_ShopId",
                table: "RationCards",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_RationDistributionLogs_CardNumber",
                table: "RationDistributionLogs",
                column: "CardNumber");

            migrationBuilder.CreateIndex(
                name: "IX_RationDistributionLogs_ShopId",
                table: "RationDistributionLogs",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_RationShops_ShopkeeperId",
                table: "RationShops",
                column: "ShopkeeperId");

            migrationBuilder.CreateIndex(
                name: "IX_RationShopStock_ShopId",
                table: "RationShopStock",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_StockAllocations_AllocatedBy",
                table: "StockAllocations",
                column: "AllocatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_StockAllocations_ShopId",
                table: "StockAllocations",
                column: "ShopId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MonthlyEntitlements");

            migrationBuilder.DropTable(
                name: "RationDistributionLogs");

            migrationBuilder.DropTable(
                name: "RationShopStock");

            migrationBuilder.DropTable(
                name: "StockAllocations");

            migrationBuilder.DropTable(
                name: "RationCards");

            migrationBuilder.DropTable(
                name: "RationShops");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
