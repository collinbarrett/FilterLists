using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261227155905_AddFakeDownloadSites : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[] { 2931, null, "Domains that impersonate software projects, including some that spread malware. The project documents a public warning for each domain, usually from the affected project itself.", null, null, null, "https://peteti-avinash.github.io/real-download/fake-sites/", "https://github.com/peteti-avinash/real-download/issues", 2, "Fake Download Sites", null, null, null });

        migrationBuilder.InsertData(
            table: "Maintainer",
            columns: new[] { "Id", "EmailAddress", "Name", "TwitterHandle", "Url" },
            values: new object[] { 235, null, "Avinash Peteti", null, "https://github.com/peteti-avinash" });

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[] { 2931, 235 });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[] { 2931, (short)2 });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 2931, 6 },
                { 2931, 47 },
                { 2931, 51 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "SegmentNumber", "Url" },
            values: new object[] { 2931, 3340, (short)1, (short)1, "https://peteti-avinash.github.io/real-download/fake-sites.txt" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2931, 235 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2931, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2931, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2931, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2931, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2931, 3340 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2931);

        migrationBuilder.DeleteData(
            table: "Maintainer",
            keyColumn: "Id",
            keyValue: 235);
    }
}
