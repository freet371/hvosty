using Hvosty;
using Xunit;

namespace Hvosty.Tests;

public class LocalizationTests
{
    public static IEnumerable<object[]> Languages() => L10n.Catalog.Keys.Select(code => new object[] { code });

    [Theory]
    [MemberData(nameof(Languages))]
    public void AllLanguages_Complete(string code)
    {
        var strings = L10n.Catalog[code];

        foreach (var property in typeof(Strings).GetProperties())
        {
            Assert.True(property.GetValue(strings) is not null, $"{code}.{property.Name} is null");
        }
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void Placeholders_Present(string code)
    {
        var t = L10n.Catalog[code];

        Assert.Contains("{0}", t.StatusTails);
        Assert.Contains("{0}", t.SubtitleFormat);
        Assert.Contains("{1}", t.SubtitleFormat);
        Assert.Contains("{0}", t.BannerTemplate);
    }

    [Theory]
    [MemberData(nameof(Languages))]
    public void DaysAgo_ContainsNumber(string code)
    {
        Assert.Contains("5", L10n.Catalog[code].DaysAgo(5));
    }

    [Theory]
    [InlineData("en", "en")]
    [InlineData("pt-BR", "pt")]
    [InlineData("zh-CN", "zh")]
    [InlineData("de-DE", "de")]
    public void Resolve_Prefixes_MapToCatalog(string requested, string expected)
    {
        Assert.Equal(L10n.Catalog[expected], L10n.Resolve(requested));
    }

    [Fact]
    public void Resolve_Unknown_FallsBackIntoCatalog()
    {
        Assert.Contains(L10n.Resolve("xx-YY"), L10n.Catalog.Values);
    }

    [Fact]
    public void ProbeText_MapsAllCodes()
    {
        Assert.Equal(Strings.En.ProbeEnabled, L10n.ProbeText("enabled"));
        Assert.Equal(Strings.En.ProbeDisabledNtfs, L10n.ProbeText("disabled_ntfs"));
        Assert.Equal(Strings.En.ProbeSystemVolume, L10n.ProbeText("system_volume"));
        Assert.Equal(Strings.En.ProbeNonSystemVolume, L10n.ProbeText("non_system_volume"));
        Assert.Equal(Strings.En.ProbeUnknown, L10n.ProbeText("whatever"));
    }

    [Fact]
    public void SupportedLanguages_AllMapToValidCatalogOrAuto()
    {
        foreach (var (code, name) in L10n.SupportedLanguages)
        {
            Assert.False(string.IsNullOrWhiteSpace(name));
            var normalized = L10n.NormalizeCode(code);
            Assert.True(normalized == "auto" || L10n.Catalog.ContainsKey(normalized));
        }
    }

    [Fact]
    public void AppSettings_Save_RoundTripsLanguage()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"hvosty-settings-test-{Guid.NewGuid():N}.json");
        try
        {
            var settings = AppSettings.Load(tempFile);
            settings.Language = "de";
            settings.Save();

            var reloaded = AppSettings.Load(tempFile);
            Assert.Equal("de", reloaded.Language);
            Assert.Equal(tempFile, reloaded.SettingsPath);
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }
}
