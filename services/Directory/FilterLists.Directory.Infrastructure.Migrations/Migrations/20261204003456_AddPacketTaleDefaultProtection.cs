using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261204003456_AddPacketTaleDefaultProtection : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "License",
            columns: new[] { "Id", "Name", "Url" },
            values: new object[] { 46, "Varies by Source", "https://blocklist.packettale.com/NOTICE.md" });

        migrationBuilder.InsertData(
            table: "Maintainer",
            columns: new[] { "Id", "EmailAddress", "Name", "TwitterHandle", "Url" },
            values: new object[] { 230, null, "PacketTale", null, "https://packettale.com/" });

        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[] { 2914, null, "Ads, tracking, malware, and phishing domains compiled from upstream blocklists, with duplicates removed and entries grouped by category. Each source retains its own license; see https://blocklist.packettale.com/NOTICE.md. The compiler code is MIT.", null, null, null, "https://blocklist.packettale.com/", "https://github.com/packettale/dns-blocklist/issues", 46, "PacketTale Default Protection", null, null, null });

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[] { 2914, 230 });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[] { 2914, (short)2 });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 2914, 2 },
                { 2914, 3 },
                { 2914, 6 },
                { 2914, 7 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "SegmentNumber", "Url" },
            values: new object[] { 2914, 3323, (short)1, (short)1, "https://blocklist.packettale.com/protection.domains.txt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2914, 230 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2914, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2914, 2 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2914, 3 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2914, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2914, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2914, 3323 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2914);

        migrationBuilder.DeleteData(
            table: "Maintainer",
            keyColumn: "Id",
            keyValue: 230);

        migrationBuilder.DeleteData(
            table: "License",
            keyColumn: "Id",
            keyValue: 46);
    }
}
