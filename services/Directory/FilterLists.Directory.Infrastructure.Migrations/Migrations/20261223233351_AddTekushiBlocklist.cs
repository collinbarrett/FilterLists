using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261223233351_AddTekushiBlocklist : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[,]
            {
                { 2924, null, "Daily updated list of live, high-confidence scam, phishing, malware and fake-pharmacy domains and URLs, supported by public evidence and re-checked before each update.", null, "support@tekushi.com", null, "https://www.tekushi.com/blocklist", "https://github.com/Laurent-Tekushi/tekushi-blocklist/issues", 24, "Tekushi Blocklist (Hosts)", null, null, null },
                { 2925, null, "Daily updated list of live, high-confidence scam, phishing, malware and fake-pharmacy domains and URLs, supported by public evidence and re-checked before each update.", null, "support@tekushi.com", null, "https://www.tekushi.com/blocklist", "https://github.com/Laurent-Tekushi/tekushi-blocklist/issues", 24, "Tekushi Blocklist (Domains)", null, null, null },
                { 2926, null, "Daily updated list of live, high-confidence scam, phishing, malware and fake-pharmacy domains and URLs, supported by public evidence and re-checked before each update.", null, "support@tekushi.com", null, "https://www.tekushi.com/blocklist", "https://github.com/Laurent-Tekushi/tekushi-blocklist/issues", 24, "Tekushi Blocklist (Adblock)", null, null, null },
                { 2927, null, "Daily updated list of live, high-confidence scam, phishing, malware and fake-pharmacy domains and URLs, supported by public evidence and re-checked before each update.", null, "support@tekushi.com", null, "https://www.tekushi.com/blocklist", "https://github.com/Laurent-Tekushi/tekushi-blocklist/issues", 24, "Tekushi Blocklist (URLs)", null, null, null }
            });

        migrationBuilder.InsertData(
            table: "Maintainer",
            columns: new[] { "Id", "EmailAddress", "Name", "TwitterHandle", "Url" },
            values: new object[] { 233, null, "Tekushi", null, "https://www.tekushi.com/" });

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[,]
            {
                { 2924, 233 },
                { 2925, 233 },
                { 2926, 233 },
                { 2927, 233 }
            });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[,]
            {
                { 2924, (short)54 },
                { 2925, (short)2 },
                { 2926, (short)3 },
                { 2926, (short)4 },
                { 2926, (short)6 },
                { 2927, (short)8 }
            });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 2924, 6 },
                { 2924, 7 },
                { 2924, 47 },
                { 2924, 51 },
                { 2925, 6 },
                { 2925, 7 },
                { 2925, 47 },
                { 2925, 51 },
                { 2926, 6 },
                { 2926, 7 },
                { 2926, 47 },
                { 2926, 51 },
                { 2927, 6 },
                { 2927, 7 },
                { 2927, 47 },
                { 2927, 51 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "SegmentNumber", "Url" },
            values: new object[,]
            {
                { 2924, 3333, (short)1, (short)1, "https://raw.githubusercontent.com/Laurent-Tekushi/tekushi-blocklist/main/hosts.txt" },
                { 2925, 3334, (short)1, (short)1, "https://raw.githubusercontent.com/Laurent-Tekushi/tekushi-blocklist/main/domains.txt" },
                { 2926, 3335, (short)1, (short)1, "https://raw.githubusercontent.com/Laurent-Tekushi/tekushi-blocklist/main/adblock.txt" },
                { 2927, 3336, (short)1, (short)1, "https://raw.githubusercontent.com/Laurent-Tekushi/tekushi-blocklist/main/urls.txt" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2924, 233 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2925, 233 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2926, 233 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2927, 233 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2924, (short)54 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2925, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2926, (short)3 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2926, (short)4 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2926, (short)6 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2927, (short)8 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2924, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2924, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2924, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2924, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2925, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2925, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2925, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2925, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2926, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2926, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2926, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2926, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2927, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2927, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2927, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2927, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2924, 3333 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2925, 3334 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2926, 3335 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2927, 3336 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2924);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2925);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2926);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2927);

        migrationBuilder.DeleteData(
            table: "Maintainer",
            keyColumn: "Id",
            keyValue: 233);
    }
}
