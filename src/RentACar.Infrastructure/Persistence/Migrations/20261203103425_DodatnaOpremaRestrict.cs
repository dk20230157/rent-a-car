using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentACar.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261203103425_DodatnaOpremaRestrict : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_RezervacijeOprema_DodatnaOprema_DodatnaOpremaId",
            table: "RezervacijeOprema");

        migrationBuilder.AddForeignKey(
            name: "FK_RezervacijeOprema_DodatnaOprema_DodatnaOpremaId",
            table: "RezervacijeOprema",
            column: "DodatnaOpremaId",
            principalTable: "DodatnaOprema",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_RezervacijeOprema_DodatnaOprema_DodatnaOpremaId",
            table: "RezervacijeOprema");

        migrationBuilder.AddForeignKey(
            name: "FK_RezervacijeOprema_DodatnaOprema_DodatnaOpremaId",
            table: "RezervacijeOprema",
            column: "DodatnaOpremaId",
            principalTable: "DodatnaOprema",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
