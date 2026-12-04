using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FashionM.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDescuentosPorMontoProforma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TipoDescuentoGeneral",
                table: "Proformas",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ValorDescuentoGeneral",
                table: "Proformas",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "TipoDescuento",
                table: "ProformaDetalles",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "ValorDescuento",
                table: "ProformaDetalles",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TipoDescuentoGeneral",
                table: "Proformas");

            migrationBuilder.DropColumn(
                name: "ValorDescuentoGeneral",
                table: "Proformas");

            migrationBuilder.DropColumn(
                name: "TipoDescuento",
                table: "ProformaDetalles");

            migrationBuilder.DropColumn(
                name: "ValorDescuento",
                table: "ProformaDetalles");
        }
    }
}
