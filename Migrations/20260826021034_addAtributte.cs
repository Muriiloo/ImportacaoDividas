using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EstudoMVC.Migrations
{
    /// <inheritdoc />
    public partial class addAtributte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cpf",
                table: "Dividas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cpf",
                table: "Dividas");
        }
    }
}
