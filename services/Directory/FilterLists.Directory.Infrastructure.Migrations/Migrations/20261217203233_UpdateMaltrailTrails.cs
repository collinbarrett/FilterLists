using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261217203233_UpdateMaltrailTrails : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "License",
            columns: new[] { "Id", "Name", "Url" },
            values: new object[] { 47, "Maltrail Trails Community Data License 1.0", "https://github.com/stamparm/trails/blob/main/LICENSE.md" });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 1908,
            column: "LicenseId",
            value: 47);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2181,
            column: "LicenseId",
            value: 47);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2182,
            column: "LicenseId",
            value: 47);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2183,
            column: "LicenseId",
            value: 47);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2184,
            column: "LicenseId",
            value: 47);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2215,
            columns: new[] { "HomeUrl", "IssuesUrl", "LicenseId" },
            values: new object[] { "https://github.com/stamparm/trails", "https://github.com/stamparm/trails/issues", 47 });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2551,
            column: "LicenseId",
            value: 47);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2552,
            column: "LicenseId",
            value: 47);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2553,
            column: "LicenseId",
            value: 47);

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 1908, 1977 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/refs/heads/main/suspicious/pua.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2181, 2320 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/refs/heads/main/suspicious/crypto_mining.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2182, 2321 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/refs/heads/main/suspicious/dynamic_domain.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2183, 2322 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/refs/heads/main/malicious/rogue_dns.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2184, 2323 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/refs/heads/main/malicious/magentocore.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2215, 2354 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/blocklist/maltrail-malware-domains.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2551, 2771 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/refs/heads/main/suspicious/i2p.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2552, 2772 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/refs/heads/main/suspicious/ipinfo.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2553, 2773 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/trails/refs/heads/main/suspicious/parking_site.txt");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 1908,
            column: "LicenseId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2181,
            column: "LicenseId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2182,
            column: "LicenseId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2183,
            column: "LicenseId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2184,
            column: "LicenseId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2215,
            columns: new[] { "HomeUrl", "IssuesUrl", "LicenseId" },
            values: new object[] { "https://github.com/stamparm/aux", "https://github.com/stamparm/aux/issues", 5 });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2551,
            column: "LicenseId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2552,
            column: "LicenseId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2553,
            column: "LicenseId",
            value: 2);

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 1908, 1977 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/maltrail/master/trails/static/suspicious/pua.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2181, 2320 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/maltrail/master/trails/static/suspicious/crypto_mining.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2182, 2321 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/maltrail/master/trails/static/suspicious/dynamic_domain.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2183, 2322 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/maltrail/master/trails/static/suspicious/rogue_dns.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2184, 2323 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/maltrail/master/trails/static/malicious/magentocore.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2215, 2354 },
            column: "Url",
            value: "https://raw.githubusercontent.com/stamparm/aux/master/maltrail-malware-domains.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2551, 2771 },
            column: "Url",
            value: "https://github.com/stamparm/maltrail/blob/master/trails/static/suspicious/i2p.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2552, 2772 },
            column: "Url",
            value: "https://github.com/stamparm/maltrail/blob/master/trails/static/suspicious/ipinfo.txt");

        migrationBuilder.UpdateData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2553, 2773 },
            column: "Url",
            value: "https://github.com/stamparm/maltrail/blob/master/trails/static/suspicious/parking_site.txt");

        migrationBuilder.DeleteData(
            table: "License",
            keyColumn: "Id",
            keyValue: 47);
    }
}
