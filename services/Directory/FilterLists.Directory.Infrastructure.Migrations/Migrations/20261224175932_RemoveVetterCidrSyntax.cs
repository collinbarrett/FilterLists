using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261224175932_RemoveVetterCidrSyntax : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2928, (short)34 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2928, (short)41 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2929, (short)34 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2930, (short)41 });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[,]
            {
                { 2928, (short)34 },
                { 2928, (short)41 },
                { 2929, (short)34 },
                { 2930, (short)41 }
            });
    }
}
