using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdapostCaini.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddDogStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Dog",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Dog");
        }
    }
}
