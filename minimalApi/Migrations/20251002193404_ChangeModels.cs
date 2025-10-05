using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace minimalApi.Migrations
{
    /// <inheritdoc />
    public partial class ChangeModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Veicles",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Marca",
                table: "Veicles",
                newName: "Mark");

            migrationBuilder.RenameColumn(
                name: "Ano",
                table: "Veicles",
                newName: "Year");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Year",
                table: "Veicles",
                newName: "Ano");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Veicles",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "Mark",
                table: "Veicles",
                newName: "Marca");
        }
    }
}
