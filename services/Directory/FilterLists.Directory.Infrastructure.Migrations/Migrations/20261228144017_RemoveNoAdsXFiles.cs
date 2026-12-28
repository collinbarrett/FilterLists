using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261228144017_RemoveNoAdsXFiles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 199, (short)71 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 200, (short)71 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 201, (short)71 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 199, 133 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 200, 133 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 201, 133 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 199, (short)3 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 200, (short)3 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 201, (short)3 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 199, 2 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 200, 2 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 201, 2 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 199, 293 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 199, 294 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 199, 295 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 200, 296 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 200, 297 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 200, 298 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 201, 299 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 201, 300 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 201, 301 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 331, 199 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 199);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 200);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 201);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[,]
            {
                { 199, null, "Born from the need to block advertisements on the increasingly popular social network, this module is a great way to complete the protection offered by Adblock Plus and X Files during daily navigation. It may be associated with the main module of the X-Files or third-party lists.", "https://www.paypal.me/gioxx/5", null, "https://abpxfiles.uservoice.com/", "https://xfiles.noads.it/", "https://github.com/gioxx/xfiles/issues", 9, "X Files: NoFacebookAds", null, null, null },
                { 200, null, "The module that serves to protect the user's navigation, seamlessly integrates to subscriptions already installed on your Adblock Plus.", "https://www.paypal.me/gioxx/5", null, "https://abpxfiles.uservoice.com/", "https://xfiles.noads.it/", "https://github.com/gioxx/xfiles/issues", 9, "X Files: HWS Harmful WebSites", null, null, null },
                { 201, null, "Specific for Italian websites but with an eye also to the most visited international, is the main form and the list officially recognized (for Italy), perfectly compatible with AdBlock Plus.", "https://www.paypal.me/gioxx/5", null, "https://abpxfiles.uservoice.com/", "https://xfiles.noads.it/", "https://github.com/gioxx/xfiles/issues", 9, "ABP X Files", null, null, null }
            });

        migrationBuilder.InsertData(
            table: "FilterListLanguage",
            columns: new[] { "FilterListId", "LanguageId" },
            values: new object[,]
            {
                { 199, (short)71 },
                { 200, (short)71 },
                { 201, (short)71 }
            });

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[,]
            {
                { 199, 133 },
                { 200, 133 },
                { 201, 133 }
            });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[,]
            {
                { 199, (short)3 },
                { 200, (short)3 },
                { 201, (short)3 }
            });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 199, 2 },
                { 200, 2 },
                { 201, 2 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "Url" },
            values: new object[,]
            {
                { 199, 293, (short)1, "https://raw.githubusercontent.com/gioxx/xfiles/master/facebook.txt" },
                { 199, 294, (short)2, "https://gitcdn.xyz/repo/gioxx/xfiles/master/facebook.txt" },
                { 199, 295, (short)3, "https://rawcdn.githack.com/gioxx/xfiles/master/facebook.txt" },
                { 200, 296, (short)1, "https://raw.githubusercontent.com/gioxx/xfiles/master/siteblock.txt" },
                { 200, 297, (short)2, "https://gitcdn.xyz/repo/gioxx/xfiles/master/siteblock.txt" },
                { 200, 298, (short)3, "https://rawcdn.githack.com/gioxx/xfiles/master/siteblock.txt" },
                { 201, 299, (short)1, "https://raw.githubusercontent.com/gioxx/xfiles/master/filtri.txt" },
                { 201, 300, (short)2, "https://gitcdn.xyz/repo/gioxx/xfiles/master/filtri.txt" },
                { 201, 301, (short)3, "https://rawcdn.githack.com/gioxx/xfiles/master/filtri.txt" }
            });

        migrationBuilder.InsertData(
            table: "Merge",
            columns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            values: new object[] { 331, 199 });
    }
}
