using System.Collections;
using System.Globalization;
using System.Resources;

namespace MinecraftClient.Tests;

/// <summary>
/// Tests for the localized configuration comments written into the generated configuration file.
/// </summary>
public sealed class ConfigCommentLocalizerTests
{
    /// <summary>Placeholder entries that the resx template always contains but MCC never uses.</summary>
    private static readonly HashSet<string> TemplateKeys = new() { "Name1", "Icon1", "Color1", "Bitmap1" };

    [Fact]
    public void ChineseCommentsAreAvailableForTheGeneratedConfig()
    {
        string? comment = ConfigCommentLocalizer.GetComment("Main.Advanced.language", "zh_cn");

        Assert.NotNull(comment);
        Assert.Contains(comment, c => c >= '一' && c <= '鿿');
    }

    [Fact]
    public void EveryConfigCommentHasAChineseTranslation()
    {
        var englishKeys = GetEnglishCommentKeys();

        Assert.NotEmpty(englishKeys);

        var missing = englishKeys
            .Where(key => ConfigCommentLocalizer.GetComment(key, "zh_cn") == null)
            .OrderBy(key => key)
            .ToList();

        Assert.Empty(missing);
    }

    [Fact]
    public void EveryChineseCommentKeepsTheLineCountOfItsEnglishSource()
    {
        var englishKeys = GetEnglishCommentKeys();

        var mismatched = englishKeys
            .Where(key =>
            {
                string? english = ConfigComments.ResourceManager.GetString(key, CultureInfo.InvariantCulture);
                string? chinese = ConfigCommentLocalizer.GetComment(key, "zh_cn");
                if (english == null || chinese == null)
                    return false;
                return CountLines(english) != CountLines(chinese);
            })
            .OrderBy(key => key)
            .ToList();

        Assert.Empty(mismatched);
    }

    [Fact]
    public void UnknownLanguageFallsBackToNoTranslation()
    {
        Assert.Null(ConfigCommentLocalizer.GetComment("Main.Advanced.language", "xx_xx"));
        Assert.Null(ConfigCommentLocalizer.GetComment("Main.Advanced.language", null));
    }

    [Fact]
    public void LanguageAliasesResolveToTheSameTranslation()
    {
        string? canonical = ConfigCommentLocalizer.GetComment("Main.Advanced.language", "zh_cn");
        string? alias = ConfigCommentLocalizer.GetComment("Main.Advanced.language", "zh-Hans");
        string? shortAlias = ConfigCommentLocalizer.GetComment("Main.Advanced.language", "zh");

        Assert.NotNull(canonical);
        Assert.Equal(canonical, alias);
        Assert.Equal(canonical, shortAlias);
    }

    /// <summary>
    /// Read every comment key from the neutral English resource set.
    /// </summary>
    private static HashSet<string> GetEnglishCommentKeys()
    {
        ResourceSet? resourceSet = ConfigComments.ResourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, false);
        Assert.NotNull(resourceSet);

        var keys = new HashSet<string>();
        foreach (DictionaryEntry entry in resourceSet!)
        {
            if (entry.Key is string key && !TemplateKeys.Contains(key))
                keys.Add(key);
        }
        return keys;
    }

    private static int CountLines(string text)
    {
        int count = 1;
        foreach (char c in text)
            if (c == '\n')
                count++;
        return count;
    }
}
