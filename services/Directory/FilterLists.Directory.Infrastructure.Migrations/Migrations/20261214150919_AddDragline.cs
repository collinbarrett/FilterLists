using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261214150919_AddDragline : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[,]
            {
                { 2918, null, "Lookalike scam sites sourced from dated public reports. Host entries expire at most 180 days after the report date.", null, null, null, "https://github.com/spider-rs/dragline", "https://github.com/spider-rs/dragline/issues", 28, "Dragline (Hosts)", null, "https://github.com/spider-rs/dragline/blob/main/POLICY.md", null },
                { 2919, null, "Lookalike scam sites sourced from dated public reports. Host entries expire at most 180 days after the report date.", null, null, null, "https://github.com/spider-rs/dragline", "https://github.com/spider-rs/dragline/issues", 28, "Dragline (Domains)", null, "https://github.com/spider-rs/dragline/blob/main/POLICY.md", null },
                { 2920, null, "Lookalike scam sites sourced from dated public reports. Host entries expire at most 180 days after the report date.", null, null, null, "https://github.com/spider-rs/dragline", "https://github.com/spider-rs/dragline/issues", 28, "Dragline (Adblock)", null, "https://github.com/spider-rs/dragline/blob/main/POLICY.md", null },
                { 2921, null, "Lookalike scam sites sourced from dated public reports. Host entries expire at most 180 days after the report date.", null, null, null, "https://github.com/spider-rs/dragline", "https://github.com/spider-rs/dragline/issues", 28, "Dragline (RPZ)", null, "https://github.com/spider-rs/dragline/blob/main/POLICY.md", null }
            });

        migrationBuilder.InsertData(
            table: "Maintainer",
            columns: new[] { "Id", "EmailAddress", "Name", "TwitterHandle", "Url" },
            values: new object[] { 232, null, "Spider", null, "https://spider.cloud/" });

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[,]
            {
                { 2918, 232 },
                { 2919, 232 },
                { 2920, 232 },
                { 2921, 232 }
            });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[,]
            {
                { 2918, (short)54 },
                { 2919, (short)2 },
                { 2920, (short)3 },
                { 2920, (short)4 },
                { 2920, (short)6 },
                { 2921, (short)25 }
            });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 2918, 7 },
                { 2918, 47 },
                { 2918, 51 },
                { 2919, 7 },
                { 2919, 47 },
                { 2919, 51 },
                { 2920, 7 },
                { 2920, 47 },
                { 2920, 51 },
                { 2921, 7 },
                { 2921, 47 },
                { 2921, 51 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "SegmentNumber", "Url" },
            values: new object[,]
            {
                { 2918, 3327, (short)1, (short)1, "https://spider-rs.github.io/dragline/hosts.txt" },
                { 2919, 3328, (short)1, (short)1, "https://spider-rs.github.io/dragline/domains.txt" },
                { 2920, 3329, (short)1, (short)1, "https://spider-rs.github.io/dragline/adblock.txt" },
                { 2921, 3330, (short)1, (short)1, "https://spider-rs.github.io/dragline/rpz.txt" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2918, 232 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2919, 232 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2920, 232 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2921, 232 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2918, (short)54 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2919, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2920, (short)3 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2920, (short)4 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2920, (short)6 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2921, (short)25 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2918, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2918, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2918, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2919, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2919, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2919, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2920, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2920, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2920, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2921, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2921, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2921, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2918, 3327 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2919, 3328 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2920, 3329 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2921, 3330 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2918);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2919);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2920);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2921);

        migrationBuilder.DeleteData(
            table: "Maintainer",
            keyColumn: "Id",
            keyValue: 232);
    }
}
