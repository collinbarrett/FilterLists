using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261217204947_AllowMaltrailTrailsModification : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "License",
            keyColumn: "Id",
            keyValue: 47,
            column: "PermitsModification",
            value: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "License",
            keyColumn: "Id",
            keyValue: 47,
            column: "PermitsModification",
            value: false);
    }
}
