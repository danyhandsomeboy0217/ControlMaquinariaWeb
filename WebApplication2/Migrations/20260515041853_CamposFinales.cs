using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication2.Migrations
{
    /// <inheritdoc />
    public partial class CamposFinales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Maquinas",
                newName: "TipoLubricante");

            migrationBuilder.RenameColumn(
                name: "Modelo",
                table: "Maquinas",
                newName: "Sublocation");

            migrationBuilder.RenameColumn(
                name: "Imagen",
                table: "Maquinas",
                newName: "PuntosLubricacion");

            migrationBuilder.RenameColumn(
                name: "Estado",
                table: "Maquinas",
                newName: "FrecuenciaLubricacion");

            migrationBuilder.AddColumn<string>(
                name: "AssetDescription",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssetID",
                table: "Maquinas",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AssetDescription",
                table: "Maquinas");

            migrationBuilder.DropColumn(
                name: "AssetID",
                table: "Maquinas");

            migrationBuilder.RenameColumn(
                name: "TipoLubricante",
                table: "Maquinas",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "Sublocation",
                table: "Maquinas",
                newName: "Modelo");

            migrationBuilder.RenameColumn(
                name: "PuntosLubricacion",
                table: "Maquinas",
                newName: "Imagen");

            migrationBuilder.RenameColumn(
                name: "FrecuenciaLubricacion",
                table: "Maquinas",
                newName: "Estado");
        }
    }
}
