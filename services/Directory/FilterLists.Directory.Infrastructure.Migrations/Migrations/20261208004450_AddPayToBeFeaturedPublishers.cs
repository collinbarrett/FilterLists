using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261208004450_AddPayToBeFeaturedPublishers : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[,]
            {
                { 2915, null, "Domains of publishers that sell awards and magazine features presented as earned. Entries are supported by emails received by project members or public sources. DNS blocking stops tracking images and links in these emails; mail-filter formats are also available.", null, null, null, "https://github.com/glitch-in-the-box/pay-to-be-featured-publishers", "https://github.com/glitch-in-the-box/pay-to-be-featured-publishers/issues", 28, "Pay-to-be-featured Publishers (Hosts)", null, null, null },
                { 2916, null, "Domains of publishers that sell awards and magazine features presented as earned. Entries are supported by emails received by project members or public sources. DNS blocking stops tracking images and links in these emails; mail-filter formats are also available.", null, null, null, "https://github.com/glitch-in-the-box/pay-to-be-featured-publishers", "https://github.com/glitch-in-the-box/pay-to-be-featured-publishers/issues", 28, "Pay-to-be-featured Publishers (Adblock)", null, null, null },
                { 2917, null, "Domains of publishers that sell awards and magazine features presented as earned. Entries are supported by emails received by project members or public sources. DNS blocking stops tracking images and links in these emails; mail-filter formats are also available.", null, null, null, "https://github.com/glitch-in-the-box/pay-to-be-featured-publishers", "https://github.com/glitch-in-the-box/pay-to-be-featured-publishers/issues", 28, "Pay-to-be-featured Publishers (Domains)", null, null, null }
            });

        migrationBuilder.InsertData(
            table: "Maintainer",
            columns: new[] { "Id", "EmailAddress", "Name", "TwitterHandle", "Url" },
            values: new object[] { 231, null, "glitch-in-the-box", null, "https://github.com/glitch-in-the-box" });

        migrationBuilder.InsertData(
            table: "Tag",
            columns: new[] { "Id", "Description", "Name" },
            values: new object[,]
            {
                { 50, "Blocks unsolicited bulk messages and their sources", "spam" },
                { 51, "Blocks deceptive offers and other scam resources", "scam" }
            });

        migrationBuilder.InsertData(
            table: "FilterListLanguage",
            columns: new[] { "FilterListId", "LanguageId" },
            values: new object[,]
            {
                { 2915, (short)37 },
                { 2916, (short)37 },
                { 2917, (short)37 }
            });

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[,]
            {
                { 2915, 231 },
                { 2916, 231 },
                { 2917, 231 }
            });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[,]
            {
                { 2915, (short)54 },
                { 2916, (short)3 },
                { 2916, (short)4 },
                { 2916, (short)6 },
                { 2917, (short)2 }
            });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 2915, 3 },
                { 2915, 50 },
                { 2915, 51 },
                { 2916, 3 },
                { 2916, 50 },
                { 2916, 51 },
                { 2917, 3 },
                { 2917, 50 },
                { 2917, 51 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "SegmentNumber", "Url" },
            values: new object[,]
            {
                { 2915, 3324, (short)1, (short)1, "https://raw.githubusercontent.com/glitch-in-the-box/pay-to-be-featured-publishers/main/lists/hosts.txt" },
                { 2916, 3325, (short)1, (short)1, "https://raw.githubusercontent.com/glitch-in-the-box/pay-to-be-featured-publishers/main/lists/adblock.txt" },
                { 2917, 3326, (short)1, (short)1, "https://raw.githubusercontent.com/glitch-in-the-box/pay-to-be-featured-publishers/main/lists/domains.txt" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2915, (short)37 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2916, (short)37 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2917, (short)37 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2915, 231 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2916, 231 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2917, 231 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2915, (short)54 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2916, (short)3 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2916, (short)4 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2916, (short)6 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2917, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2915, 3 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2915, 50 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2915, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2916, 3 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2916, 50 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2916, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2917, 3 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2917, 50 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2917, 51 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2915, 3324 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2916, 3325 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2917, 3326 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2915);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2916);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2917);

        migrationBuilder.DeleteData(
            table: "Maintainer",
            keyColumn: "Id",
            keyValue: 231);

        migrationBuilder.DeleteData(
            table: "Tag",
            keyColumn: "Id",
            keyValue: 50);

        migrationBuilder.DeleteData(
            table: "Tag",
            keyColumn: "Id",
            keyValue: 51);
    }
}
