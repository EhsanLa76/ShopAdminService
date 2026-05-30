using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopAdminService.Migrations
{
    /// <inheritdoc />
    public partial class cvEditFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PropertyCategory_Category_ProductPropertyId",
                table: "PropertyCategory");

            migrationBuilder.CreateTable(
                name: "OutBoxMessage",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Topic = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Attempts = table.Column<int>(type: "int", nullable: false),
                    NextAttemptAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MessageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutBoxMessage", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PropertyCategory_CategoryId",
                table: "PropertyCategory",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyCategory_Category_CategoryId",
                table: "PropertyCategory",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PropertyCategory_Category_CategoryId",
                table: "PropertyCategory");

            migrationBuilder.DropTable(
                name: "OutBoxMessage");

            migrationBuilder.DropIndex(
                name: "IX_PropertyCategory_CategoryId",
                table: "PropertyCategory");

            migrationBuilder.AddForeignKey(
                name: "FK_PropertyCategory_Category_ProductPropertyId",
                table: "PropertyCategory",
                column: "ProductPropertyId",
                principalTable: "Category",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
