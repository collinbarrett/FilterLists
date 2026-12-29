using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261229184347_UpdateTekushiPolicyAndSubmissionUrls : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2924,
            columns: new[] { "PolicyUrl", "SubmissionUrl" },
            values: new object[] { "https://github.com/Laurent-Tekushi/tekushi-blocklist/blob/main/CONTRIBUTING.md", "https://github.com/Laurent-Tekushi/tekushi-blocklist/issues/new?template=missing_threat.yml" });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2925,
            columns: new[] { "PolicyUrl", "SubmissionUrl" },
            values: new object[] { "https://github.com/Laurent-Tekushi/tekushi-blocklist/blob/main/CONTRIBUTING.md", "https://github.com/Laurent-Tekushi/tekushi-blocklist/issues/new?template=missing_threat.yml" });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2926,
            columns: new[] { "PolicyUrl", "SubmissionUrl" },
            values: new object[] { "https://github.com/Laurent-Tekushi/tekushi-blocklist/blob/main/CONTRIBUTING.md", "https://github.com/Laurent-Tekushi/tekushi-blocklist/issues/new?template=missing_threat.yml" });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2927,
            columns: new[] { "PolicyUrl", "SubmissionUrl" },
            values: new object[] { "https://github.com/Laurent-Tekushi/tekushi-blocklist/blob/main/CONTRIBUTING.md", "https://github.com/Laurent-Tekushi/tekushi-blocklist/issues/new?template=missing_threat.yml" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2924,
            columns: new[] { "PolicyUrl", "SubmissionUrl" },
            values: new object[] { null, null });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2925,
            columns: new[] { "PolicyUrl", "SubmissionUrl" },
            values: new object[] { null, null });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2926,
            columns: new[] { "PolicyUrl", "SubmissionUrl" },
            values: new object[] { null, null });

        migrationBuilder.UpdateData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2927,
            columns: new[] { "PolicyUrl", "SubmissionUrl" },
            values: new object[] { null, null });
    }
}
