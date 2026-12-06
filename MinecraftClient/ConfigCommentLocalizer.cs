using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;

namespace MinecraftClient
{
    /// <summary>
    /// Localized comments written into the generated configuration file.
    /// </summary>
    /// <remarks>
    /// The English comments live in the ConfigComments resx, which is compiled into the main assembly.
    /// Translated comments are stored as JSON files embedded in the main assembly as well: a satellite
    /// assembly would not be part of the published single file executable, so it would never reach the user.
    /// </remarks>
    internal static class ConfigCommentLocalizer
    {
        /// <summary>Prefix of the embedded JSON resource names that hold the translated comments.</summary>
        private const string ResourcePrefix = "ConfigComments.comments.";

        /// <summary>Language codes that share one translation file.</summary>
        private static readonly Dictionary<string, string> LanguageAliases = new()
        {
            ["zh"] = "zh_cn",
            ["zh_hans"] = "zh_cn",
            ["zh_hans_cn"] = "zh_cn",
            ["zh_cn"] = "zh_cn"
        };

        private static readonly object loadLock = new();
        private static Dictionary<string, Dictionary<string, string>>? loadedComments;

        /// <summary>
        /// Language codes that have a translation file available.
        /// </summary>
        public static IReadOnlyCollection<string> AvailableLanguages
        {
            get
            {
                EnsureLoaded();
                return loadedComments!.Keys;
            }
        }

        /// <summary>
        /// Get the translated comment for a configuration key.
        /// </summary>
        /// <param name="key">Configuration comment key, for example "Main.Advanced.language"</param>
        /// <param name="language">Game language code, for example "zh_cn"</param>
        /// <returns>The translated comment, or null when no translation exists for that key and language</returns>
        public static string? GetComment(string key, string? language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return null;

            EnsureLoaded();

            string normalized = NormalizeLanguage(language);
            if (normalized.Length == 0)
                return null;

            if (!loadedComments!.TryGetValue(normalized, out Dictionary<string, string>? comments))
                return null;

            return comments.TryGetValue(key, out string? comment) ? comment : null;
        }

        /// <summary>
        /// Normalize a game language code to the code used by the translation files.
        /// </summary>
        private static string NormalizeLanguage(string language)
        {
            string normalized = language.Trim().Replace('-', '_').ToLowerInvariant();
            if (LanguageAliases.TryGetValue(normalized, out string? alias))
                return alias;
            return normalized;
        }

        private static void EnsureLoaded()
        {
            if (loadedComments != null)
                return;

            lock (loadLock)
            {
                if (loadedComments != null)
                    return;

                Dictionary<string, Dictionary<string, string>> result = new();
                Assembly assembly = typeof(ConfigCommentLocalizer).Assembly;

                foreach (string resourceName in assembly.GetManifestResourceNames())
                {
                    if (!resourceName.StartsWith(ResourcePrefix, StringComparison.Ordinal))
                        continue;

                    string language = resourceName.Substring(ResourcePrefix.Length);
                    int dot = language.LastIndexOf('.');
                    if (dot > 0)
                        language = language.Substring(0, dot);

                    using Stream? stream = assembly.GetManifestResourceStream(resourceName);
                    if (stream == null)
                        continue;

                    Dictionary<string, string>? comments = ParseComments(stream);
                    if (comments != null)
                        result[language] = comments;
                }

                loadedComments = result;
            }
        }

        /// <summary>
        /// Parse a translation file that maps configuration comment keys to translated text.
        /// </summary>
        private static Dictionary<string, string>? ParseComments(Stream stream)
        {
            try
            {
                Dictionary<string, string>? parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(stream);
                return parsed;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
