using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261130022144_AddKageSoftware : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Software",
            columns: new[] { "Id", "Description", "DownloadUrl", "HomeUrl", "Name" },
            values: new object[] { (short)48, "Native macOS network stealth and telemetry shield with encrypted DNS-over-TLS and a live multi-feed threat sinkhole.", "https://gitlab.com/YKupriyanov/Kage/-/releases/permalink/latest/downloads/Kage-macOS.zip", "https://gitlab.com/YKupriyanov/Kage", "Kage" });

        migrationBuilder.InsertData(
            table: "SoftwareSyntax",
            columns: new[] { "SoftwareId", "SyntaxId" },
            values: new object[,]
            {
                { (short)48, (short)1 },
                { (short)48, (short)2 },
                { (short)48, (short)9 },
                { (short)48, (short)54 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "SoftwareSyntax",
            keyColumns: new[] { "SoftwareId", "SyntaxId" },
            keyValues: new object[] { (short)48, (short)1 });

        migrationBuilder.DeleteData(
            table: "SoftwareSyntax",
            keyColumns: new[] { "SoftwareId", "SyntaxId" },
            keyValues: new object[] { (short)48, (short)2 });

        migrationBuilder.DeleteData(
            table: "SoftwareSyntax",
            keyColumns: new[] { "SoftwareId", "SyntaxId" },
            keyValues: new object[] { (short)48, (short)9 });

        migrationBuilder.DeleteData(
            table: "SoftwareSyntax",
            keyColumns: new[] { "SoftwareId", "SyntaxId" },
            keyValues: new object[] { (short)48, (short)54 });

        migrationBuilder.DeleteData(
            table: "Software",
            keyColumn: "Id",
            keyValue: (short)48);
    }
}
