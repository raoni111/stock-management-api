using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace stock_management.Repository.Migrations
{
    /// <inheritdoc />
    public partial class updatetableproductsale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Sale_Products_ProductId",
                table: "Product_Sale");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Product_Sale",
                table: "Product_Sale");

            migrationBuilder.RenameTable(
                name: "Product_Sale",
                newName: "Product_Sales");

            migrationBuilder.RenameIndex(
                name: "IX_Product_Sale_ProductId",
                table: "Product_Sales",
                newName: "IX_Product_Sales_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Product_Sales",
                table: "Product_Sales",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Sales_Products_ProductId",
                table: "Product_Sales",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_Sales_Products_ProductId",
                table: "Product_Sales");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Product_Sales",
                table: "Product_Sales");

            migrationBuilder.RenameTable(
                name: "Product_Sales",
                newName: "Product_Sale");

            migrationBuilder.RenameIndex(
                name: "IX_Product_Sales_ProductId",
                table: "Product_Sale",
                newName: "IX_Product_Sale_ProductId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Product_Sale",
                table: "Product_Sale",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Sale_Products_ProductId",
                table: "Product_Sale",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
