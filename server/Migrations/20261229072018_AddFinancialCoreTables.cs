using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace server.Migrations;

/// <inheritdoc />
public partial class _20261229072018_AddFinancialCoreTables : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "CorporateCards",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ApplicationId = table.Column<int>(type: "integer", nullable: false),
                HolderName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                CardNumber = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                ExpiryDate = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                Cvv = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                MonthlyLimit = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                SpentThisMonth = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                CashbackBalance = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                IssuedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CorporateCards", x => x.Id);
                table.ForeignKey(
                    name: "FK_CorporateCards_CardApplications_ApplicationId",
                    column: x => x.ApplicationId,
                    principalTable: "CardApplications",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CardTransactions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CorporateCardId = table.Column<int>(type: "integer", nullable: false),
                Merchant = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                CashbackEarned = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CardTransactions", x => x.Id);
                table.ForeignKey(
                    name: "FK_CardTransactions_CorporateCards_CorporateCardId",
                    column: x => x.CorporateCardId,
                    principalTable: "CorporateCards",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CardTransactions_CorporateCardId",
            table: "CardTransactions",
            column: "CorporateCardId");

        migrationBuilder.CreateIndex(
            name: "IX_CorporateCards_ApplicationId",
            table: "CorporateCards",
            column: "ApplicationId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CardTransactions");

        migrationBuilder.DropTable(
            name: "CorporateCards");
    }
}
