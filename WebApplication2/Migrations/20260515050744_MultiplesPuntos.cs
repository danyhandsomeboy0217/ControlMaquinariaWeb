using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication2.Migrations
{
    /// <inheritdoc />
    public partial class MultiplesPuntos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Imagen1",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Imagen2",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Imagen3",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Punto1",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Punto2",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Punto3",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Imagen1",
                table: "Maquinas");

            migrationBuilder.DropColumn(
                name: "Imagen2",
                table: "Maquinas");

            migrationBuilder.DropColumn(
                name: "Imagen3",
                table: "Maquinas");

            migrationBuilder.DropColumn(
                name: "Punto1",
                table: "Maquinas");

            migrationBuilder.DropColumn(
                name: "Punto2",
                table: "Maquinas");

            migrationBuilder.DropColumn(
                name: "Punto3",
                table: "Maquinas");
        }
    }
}
