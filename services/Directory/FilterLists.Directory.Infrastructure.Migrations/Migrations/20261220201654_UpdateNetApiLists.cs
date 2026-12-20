using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261220201654_UpdateNetApiLists : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2876,
            column: "Description",
            value: "Domains identified by NetAPI on sinkhole name servers or related to confirmed phishing, and phishing domains confirmed by CERT Polska. One domain per line.");

        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[,]
            {
                { 2922, null, "Adult websites found by NetAPI's crawler on domain homepages when at least two signals agree, such as explicit wording, age gates, adult payment or advertising networks, or an RTA label. One domain per line, updated daily.", null, null, null, "https://netapi.com/list-of-adult-websites/", null, 24, "NetAPI Adult Websites (Strict)", null, null, null },
                { 2923, null, "The strict list plus domains with a single adult signal. Broader, for filtering where some false positives are acceptable. One domain per line, updated daily.", null, null, null, "https://netapi.com/list-of-adult-websites/", null, 24, "NetAPI Adult Websites (Extended)", null, null, null }
            });

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2876, 3284 },
            column: "Url",
            value: "https://netapi.com/api2/netapi-compromised-domains.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2877, 3285 },
            column: "Url",
            value: "https://netapi.com/api2/netapi-compromised-ips.txt");

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[,]
            {
                { 2922, 222 },
                { 2923, 222 }
            });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[,]
            {
                { 2922, (short)2 },
                { 2923, (short)2 }
            });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 2922, 11 },
                { 2923, 11 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "SegmentNumber", "Url" },
            values: new object[,]
            {
                { 2922, 3331, (short)1, (short)1, "https://netapi.com/api2/netapi-adult-strict.txt" },
                { 2923, 3332, (short)1, (short)1, "https://netapi.com/api2/netapi-adult-extended.txt" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2922, 222 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2923, 222 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2922, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2923, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2922, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2923, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2922, 3331 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2923, 3332 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2922);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2923);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2876,
            column: "Description",
            value: "Domains seen in public malware, phishing and compromise feeds within the last 24 hours, one domain per line. Updated daily.");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2876, 3284 },
            column: "Url",
            value: "https://netapi.com/zf-api/f/compromised/domains/live/");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2877, 3285 },
            column: "Url",
            value: "https://netapi.com/zf-api/f/compromised/ip/live/");
    }
}
