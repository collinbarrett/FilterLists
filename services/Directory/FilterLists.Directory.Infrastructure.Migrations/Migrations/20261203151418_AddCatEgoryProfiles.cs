using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilterLists.Directory.Infrastructure.Migrations.Migrations;

/// <inheritdoc />
public partial class _20261203151418_AddCatEgoryProfiles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "FilterList",
            columns: new[] { "Id", "ChatUrl", "Description", "DonateUrl", "EmailAddress", "ForumUrl", "HomeUrl", "IssuesUrl", "LicenseId", "Name", "OnionUrl", "PolicyUrl", "SubmissionUrl" },
            values: new object[,]
            {
                { 2902, null, "Blocks confirmed phishing, malware, scams, malicious downloads, command-and-control and look-alike domains. Global coverage with a focus on Turkish sites and Turkish-brand phishing. Rebuilt several times daily from Cat-Egory's open web-categorisation and threat database.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 28, "Cat-Egory Security Threats (Adblock)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2903, null, "Blocks confirmed phishing, malware, scams, malicious downloads, command-and-control and look-alike domains. Global coverage with a focus on Turkish sites and Turkish-brand phishing. Rebuilt several times daily from Cat-Egory's open web-categorisation and threat database.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 28, "Cat-Egory Security Threats (Hosts)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2904, null, "Blocks confirmed phishing, malware, scams, malicious downloads, command-and-control and look-alike domains. Global coverage with a focus on Turkish sites and Turkish-brand phishing. Rebuilt several times daily from Cat-Egory's open web-categorisation and threat database.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 28, "Cat-Egory Security Threats (Domains)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2905, null, "Blocks confirmed phishing, malware, scams, malicious downloads, command-and-control and look-alike domains. Global coverage with a focus on Turkish sites and Turkish-brand phishing. Rebuilt several times daily from Cat-Egory's open web-categorisation and threat database.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 28, "Cat-Egory Security Threats (RPZ)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2906, null, "Includes Cat-Egory Security Threats and blocks adult content, licensed and illegal gambling, illegal drugs, violence, weapons, hate and discrimination, and proxy/unblocker services. Global coverage with a focus on Turkish sites. Rebuilt several times daily. Attribution: Cat-Egory contributors.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 24, "Cat-Egory Family Filter (Adblock)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2907, null, "Includes Cat-Egory Security Threats and blocks adult content, licensed and illegal gambling, illegal drugs, violence, weapons, hate and discrimination, and proxy/unblocker services. Global coverage with a focus on Turkish sites. Rebuilt several times daily. Attribution: Cat-Egory contributors.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 24, "Cat-Egory Family Filter (Hosts)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2908, null, "Includes Cat-Egory Security Threats and blocks adult content, licensed and illegal gambling, illegal drugs, violence, weapons, hate and discrimination, and proxy/unblocker services. Global coverage with a focus on Turkish sites. Rebuilt several times daily. Attribution: Cat-Egory contributors.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 24, "Cat-Egory Family Filter (Domains)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2909, null, "Includes Cat-Egory Security Threats and blocks adult content, licensed and illegal gambling, illegal drugs, violence, weapons, hate and discrimination, and proxy/unblocker services. Global coverage with a focus on Turkish sites. Rebuilt several times daily. Attribution: Cat-Egory contributors.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 24, "Cat-Egory Family Filter (RPZ)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2910, null, "Includes Cat-Egory Family Filter (confirmed security threats, adult content, gambling, illegal drugs, violence, weapons, hate and discrimination, and proxy/unblocker services) and adds piracy sites. Global coverage with a focus on Turkish sites. Rebuilt several times daily. Attribution: Cat-Egory contributors.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 24, "Cat-Egory Business Filter (Adblock)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2911, null, "Includes Cat-Egory Family Filter (confirmed security threats, adult content, gambling, illegal drugs, violence, weapons, hate and discrimination, and proxy/unblocker services) and adds piracy sites. Global coverage with a focus on Turkish sites. Rebuilt several times daily. Attribution: Cat-Egory contributors.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 24, "Cat-Egory Business Filter (Hosts)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2912, null, "Includes Cat-Egory Family Filter (confirmed security threats, adult content, gambling, illegal drugs, violence, weapons, hate and discrimination, and proxy/unblocker services) and adds piracy sites. Global coverage with a focus on Turkish sites. Rebuilt several times daily. Attribution: Cat-Egory contributors.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 24, "Cat-Egory Business Filter (Domains)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" },
                { 2913, null, "Includes Cat-Egory Family Filter (confirmed security threats, adult content, gambling, illegal drugs, violence, weapons, hate and discrimination, and proxy/unblocker services) and adds piracy sites. Global coverage with a focus on Turkish sites. Rebuilt several times daily. Attribution: Cat-Egory contributors.", null, null, null, "https://cat-egory.org/feeds", "https://github.com/L4zyK0ala/Cat-Egory/issues", 24, "Cat-Egory Business Filter (RPZ)", null, "https://cat-egory.org/accuracy", "https://cat-egory.org/submit" }
            });

        migrationBuilder.InsertData(
            table: "Maintainer",
            columns: new[] { "Id", "EmailAddress", "Name", "TwitterHandle", "Url" },
            values: new object[] { 229, null, "L4zyK0ala", null, "https://github.com/L4zyK0ala" });

        migrationBuilder.InsertData(
            table: "FilterListLanguage",
            columns: new[] { "FilterListId", "LanguageId" },
            values: new object[,]
            {
                { 2902, (short)161 },
                { 2903, (short)161 },
                { 2904, (short)161 },
                { 2905, (short)161 },
                { 2906, (short)161 },
                { 2907, (short)161 },
                { 2908, (short)161 },
                { 2909, (short)161 },
                { 2910, (short)161 },
                { 2911, (short)161 },
                { 2912, (short)161 },
                { 2913, (short)161 }
            });

        migrationBuilder.InsertData(
            table: "FilterListMaintainer",
            columns: new[] { "FilterListId", "MaintainerId" },
            values: new object[,]
            {
                { 2902, 229 },
                { 2903, 229 },
                { 2904, 229 },
                { 2905, 229 },
                { 2906, 229 },
                { 2907, 229 },
                { 2908, 229 },
                { 2909, 229 },
                { 2910, 229 },
                { 2911, 229 },
                { 2912, 229 },
                { 2913, 229 }
            });

        migrationBuilder.InsertData(
            table: "FilterListSyntax",
            columns: new[] { "FilterListId", "SyntaxId" },
            values: new object[,]
            {
                { 2902, (short)47 },
                { 2903, (short)54 },
                { 2904, (short)2 },
                { 2905, (short)25 },
                { 2906, (short)47 },
                { 2907, (short)54 },
                { 2908, (short)2 },
                { 2909, (short)25 },
                { 2910, (short)47 },
                { 2911, (short)54 },
                { 2912, (short)2 },
                { 2913, (short)25 }
            });

        migrationBuilder.InsertData(
            table: "FilterListTag",
            columns: new[] { "FilterListId", "TagId" },
            values: new object[,]
            {
                { 2902, 6 },
                { 2902, 7 },
                { 2902, 47 },
                { 2903, 6 },
                { 2903, 7 },
                { 2903, 47 },
                { 2904, 6 },
                { 2904, 7 },
                { 2904, 47 },
                { 2905, 6 },
                { 2905, 7 },
                { 2905, 47 },
                { 2906, 6 },
                { 2906, 7 },
                { 2906, 11 },
                { 2906, 12 },
                { 2906, 17 },
                { 2906, 47 },
                { 2906, 49 },
                { 2907, 6 },
                { 2907, 7 },
                { 2907, 11 },
                { 2907, 12 },
                { 2907, 17 },
                { 2907, 47 },
                { 2907, 49 },
                { 2908, 6 },
                { 2908, 7 },
                { 2908, 11 },
                { 2908, 12 },
                { 2908, 17 },
                { 2908, 47 },
                { 2908, 49 },
                { 2909, 6 },
                { 2909, 7 },
                { 2909, 11 },
                { 2909, 12 },
                { 2909, 17 },
                { 2909, 47 },
                { 2909, 49 },
                { 2910, 6 },
                { 2910, 7 },
                { 2910, 11 },
                { 2910, 12 },
                { 2910, 17 },
                { 2910, 24 },
                { 2910, 47 },
                { 2910, 49 },
                { 2911, 6 },
                { 2911, 7 },
                { 2911, 11 },
                { 2911, 12 },
                { 2911, 17 },
                { 2911, 24 },
                { 2911, 47 },
                { 2911, 49 },
                { 2912, 6 },
                { 2912, 7 },
                { 2912, 11 },
                { 2912, 12 },
                { 2912, 17 },
                { 2912, 24 },
                { 2912, 47 },
                { 2912, 49 },
                { 2913, 6 },
                { 2913, 7 },
                { 2913, 11 },
                { 2913, 12 },
                { 2913, 17 },
                { 2913, 24 },
                { 2913, 47 },
                { 2913, 49 }
            });

        migrationBuilder.InsertData(
            table: "FilterListViewUrl",
            columns: new[] { "FilterListId", "Id", "Primariness", "SegmentNumber", "Url" },
            values: new object[,]
            {
                { 2902, 3311, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-security.adblock" },
                { 2903, 3312, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-security.hosts" },
                { 2904, 3313, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-security.txt" },
                { 2905, 3314, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-security.rpz" },
                { 2906, 3315, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-family.adblock" },
                { 2907, 3316, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-family.hosts" },
                { 2908, 3317, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-family.txt" },
                { 2909, 3318, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-family.rpz" },
                { 2910, 3319, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-business.adblock" },
                { 2911, 3320, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-business.hosts" },
                { 2912, 3321, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-business.txt" },
                { 2913, 3322, (short)1, (short)1, "https://api.cat-egory.org/api/v1/feeds/profile-business.rpz" }
            });

        migrationBuilder.InsertData(
            table: "Merge",
            columns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            values: new object[,]
            {
                { 2906, 2902 },
                { 2907, 2903 },
                { 2908, 2904 },
                { 2909, 2905 },
                { 2910, 2906 },
                { 2911, 2907 },
                { 2912, 2908 },
                { 2913, 2909 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2902, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2903, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2904, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2905, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2906, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2907, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2908, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2909, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2910, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2911, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2912, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListLanguage",
            keyColumns: new[] { "FilterListId", "LanguageId" },
            keyValues: new object[] { 2913, (short)161 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2902, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2903, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2904, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2905, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2906, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2907, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2908, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2909, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2910, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2911, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2912, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListMaintainer",
            keyColumns: new[] { "FilterListId", "MaintainerId" },
            keyValues: new object[] { 2913, 229 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2902, (short)47 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2903, (short)54 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2904, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2905, (short)25 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2906, (short)47 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2907, (short)54 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2908, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2909, (short)25 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2910, (short)47 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2911, (short)54 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2912, (short)2 });

        migrationBuilder.DeleteData(
            table: "FilterListSyntax",
            keyColumns: new[] { "FilterListId", "SyntaxId" },
            keyValues: new object[] { 2913, (short)25 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2902, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2902, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2902, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2903, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2903, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2903, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2904, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2904, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2904, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2905, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2905, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2905, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2906, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2906, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2906, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2906, 12 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2906, 17 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2906, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2906, 49 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2907, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2907, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2907, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2907, 12 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2907, 17 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2907, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2907, 49 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2908, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2908, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2908, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2908, 12 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2908, 17 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2908, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2908, 49 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2909, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2909, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2909, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2909, 12 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2909, 17 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2909, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2909, 49 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2910, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2910, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2910, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2910, 12 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2910, 17 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2910, 24 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2910, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2910, 49 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2911, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2911, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2911, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2911, 12 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2911, 17 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2911, 24 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2911, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2911, 49 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2912, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2912, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2912, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2912, 12 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2912, 17 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2912, 24 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2912, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2912, 49 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2913, 6 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2913, 7 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2913, 11 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2913, 12 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2913, 17 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2913, 24 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2913, 47 });

        migrationBuilder.DeleteData(
            table: "FilterListTag",
            keyColumns: new[] { "FilterListId", "TagId" },
            keyValues: new object[] { 2913, 49 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2902, 3311 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2903, 3312 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2904, 3313 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2905, 3314 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2906, 3315 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2907, 3316 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2908, 3317 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2909, 3318 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2910, 3319 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2911, 3320 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2912, 3321 });

        migrationBuilder.DeleteData(
            table: "FilterListViewUrl",
            keyColumns: new[] { "FilterListId", "Id" },
            keyValues: new object[] { 2913, 3322 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 2906, 2902 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 2907, 2903 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 2908, 2904 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 2909, 2905 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 2910, 2906 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 2911, 2907 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 2912, 2908 });

        migrationBuilder.DeleteData(
            table: "Merge",
            keyColumns: new[] { "IncludedInFilterListId", "IncludesFilterListId" },
            keyValues: new object[] { 2913, 2909 });

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2902);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2903);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2904);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2905);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2906);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2907);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2908);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2909);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2910);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2911);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2912);

        migrationBuilder.DeleteData(
            table: "FilterList",
            keyColumn: "Id",
            keyValue: 2913);

        migrationBuilder.DeleteData(
            table: "Maintainer",
            keyColumn: "Id",
            keyValue: 229);
    }
}
