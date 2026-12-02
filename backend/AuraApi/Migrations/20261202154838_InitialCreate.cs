using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuraApi.Migrations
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
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Slug = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,0)", precision: 18, scale: 0, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductSpecs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSpecs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSpecs_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "Description", "Image", "Name", "Price", "Slug" },
                values: new object[,]
                {
                    { 1, "Mac", "Laptop 1,24 kg với chip M4, RAM 16 GB và hai cổng Thunderbolt 4.", "/images/macbook-air-13-m4.webp", "MacBook Air 13 inch M4", 26490000m, "macbook-air-13-m4" },
                    { 2, "iPhone", "Ba camera 48 MP, chip A19 Pro và màn hình ProMotion.", "/images/iphone-17-pro.webp", "iPhone 17 Pro", 31990000m, "iphone-17-pro" },
                    { 3, "iPad", "Chip M3, màn hình Liquid Retina và hỗ trợ Apple Pencil Pro.", "/images/ipad-air-11-m3.webp", "iPad Air 11 inch M3 Wi-Fi", 16690000m, "ipad-air-11-m3" },
                    { 4, "Apple Watch", "Màn hình luôn bật và theo dõi vận động trên cổ tay.", "/images/apple-watch-series-11.webp", "Apple Watch Series 11 GPS 42mm", 8990000m, "apple-watch-series-11" }
                });

            migrationBuilder.InsertData(
                table: "ProductSpecs",
                columns: new[] { "Id", "Label", "ProductId", "Value" },
                values: new object[,]
                {
                    { 1, "Chip", 1, "Apple M4" },
                    { 2, "Màn hình", 1, "Liquid Retina 13,6 inch" },
                    { 3, "Bộ nhớ", 1, "RAM 16 GB" },
                    { 4, "Chip", 2, "Apple A19 Pro" },
                    { 5, "Màn hình", 2, "OLED 6,3 inch, đến 120 Hz" },
                    { 6, "Camera sau", 2, "Hệ thống ba camera 48 MP" },
                    { 7, "Chip", 3, "Apple M3" },
                    { 8, "Màn hình", 3, "Liquid Retina 11 inch" },
                    { 9, "Bút cảm ứng", 3, "Hỗ trợ Apple Pencil Pro" },
                    { 10, "Vỏ", 4, "Nhôm 42 mm" },
                    { 11, "Màn hình", 4, "Retina OLED luôn bật" },
                    { 12, "Độ sáng", 4, "Tối đa 2.000 nit" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                table: "Products",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSpecs_ProductId",
                table: "ProductSpecs",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProductSpecs");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
