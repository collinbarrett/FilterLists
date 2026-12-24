using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261224174045_AddVetterBlocklists : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "License",
            columns: new[] { "Id", "Name", "PermitsCommercialUse", "Url" },
            values: new object[] { 48, "Vetter Terms of Use", true, "https://vetter.sh/terms.html" });

        migrationBuilder.InsertData(
            table: "Maintainer",
            columns: new[] { "Id", "EmailAddress", "Name", "TwitterHandle", "Url" },
            values: new object[] { 234, null, "Hayden James", null, "https://vetter.sh/" });

        migrationBuilder.InsertData(
            table: "Tag",
            columns: new[] { "Id", "Description", "Name" },
            values: new object[] { 52, "Blocks malicious network traffic using IP addresses", "firewall" });

        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[,]
            {
                { 2928, null, "IP addresses seen attacking Vetter's own servers in the last 7 days: exploit probes, SSH, mail and admin login brute force, port scans and bad bots. Built from Vetter's own evidence, not a compilation of other lists. Rebuilt hourly; entries expire seven days after the last attack, and search engine crawlers, CDNs and large shared networks are never listed.", null, null, null, "https://vetter.sh/", "https://github.com/vetter-sh/vetter/issues", 48, "Vetter", null, "https://vetter.sh/terms.html", null },
                { 2929, null, "IPv4-only version of Vetter's 7-day IP blocklist.", null, null, null, "https://vetter.sh/", "https://github.com/vetter-sh/vetter/issues", 48, "Vetter (IPv4)", null, "https://vetter.sh/terms.html", null },
                { 2930, null, "IPv6-only version of Vetter's 7-day IP blocklist.", null, null, null, "https://vetter.sh/", "https://github.com/vetter-sh/vetter/issues", 48, "Vetter (IPv6)", null, "https://vetter.sh/terms.html", null }
            });

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[,]
            {
                { 2928, 234 },
                { 2929, 234 },
                { 2930, 234 }
            });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[,]
            {
                { 2928, (short)9 },
                { 2928, (short)34 },
                { 2928, (short)39 },
                { 2928, (short)41 },
                { 2929, (short)9 },
                { 2929, (short)34 },
                { 2930, (short)39 },
                { 2930, (short)41 }
            });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 2928, 6 },
                { 2928, 47 },
                { 2928, 52 },
                { 2929, 6 },
                { 2929, 47 },
                { 2929, 52 },
                { 2930, 6 },
                { 2930, 47 },
                { 2930, 52 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "SegmentNumber", "Url" },
            values: new object[,]
            {
                { 2928, 3337, (short)1, (short)1, "https://vetter.sh/lists/vetter-all-7d.txt" },
                { 2929, 3338, (short)1, (short)1, "https://vetter.sh/lists/vetter-all-7d.v4.txt" },
                { 2930, 3339, (short)1, (short)1, "https://vetter.sh/lists/vetter-all-7d.v6.txt" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2928, 234 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2929, 234 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2930, 234 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2928, (short)9 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2928, (short)34 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2928, (short)39 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2928, (short)41 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2929, (short)9 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2929, (short)34 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2930, (short)39 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2930, (short)41 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2928, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2928, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2928, 52 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2929, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2929, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2929, 52 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2930, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2930, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2930, 52 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2928, 3337 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2929, 3338 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2930, 3339 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2928);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2929);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2930);

        migrationBuilder.DeleteData(
            table: "Maintainer",
            keyColumn: "Id",
            keyValue: 234);

        migrationBuilder.DeleteData(
            table: "Tag",
            keyColumn: "Id",
            keyValue: 52);

        migrationBuilder.DeleteData(
            table: "License",
            keyColumn: "Id",
            keyValue: 48);
    }
}
