using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace E_CommerceAPI.Migrations
{
    /// <inheritdoc />
    public partial class Fix2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_News_User",
                table: "News");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Category",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Color",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Model",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_User",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "StorageId",
                table: "Products");

            migrationBuilder.AddForeignKey(
                name: "FK_News_User",
                table: "News",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Category",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Color",
                table: "Products",
                column: "ColorId",
                principalTable: "Colors",
                principalColumn: "ColorId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Model",
                table: "Products",
                column: "ModelId",
                principalTable: "Models",
                principalColumn: "ModelId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_User",
                table: "Products",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_News_User",
                table: "News");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Category",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Color",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Model",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_User",
                table: "Products");

            migrationBuilder.AddColumn<int>(
                name: "StorageId",
                table: "Products",
                type: "integer",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_News_User",
                table: "News",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Category",
                table: "Products",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Color",
                table: "Products",
                column: "ColorId",
                principalTable: "Colors",
                principalColumn: "ColorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Model",
                table: "Products",
                column: "ModelId",
                principalTable: "Models",
                principalColumn: "ModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_User",
                table: "Products",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId");
        }
    }
}
