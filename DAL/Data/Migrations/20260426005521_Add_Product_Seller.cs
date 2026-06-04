using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_Product_Seller : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Seller_Id",
                table: "Products",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Seller_Id",
                table: "Products",
                column: "Seller_Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_AspNetUsers_Seller_Id",
                table: "Products",
                column: "Seller_Id",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_AspNetUsers_Seller_Id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_Seller_Id",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Seller_Id",
                table: "Products");
        }
    }
}
