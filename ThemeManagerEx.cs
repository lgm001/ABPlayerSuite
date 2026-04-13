using System;
using System.Windows;

namespace ABPlayerSuite
{
    /// <summary>
    /// MahApps Steel light/dark swap via <see cref="Application.Resources"/> merged dictionary slot
    /// (see <c>App.xaml</c>: index 2 after Controls and Fonts).
    /// </summary>
    public static class ThemeManagerEx
    {
        public const int ThemeDictionaryIndex = 2;

        private const string DarkSteelPackUri =
            "pack://application:,,,/MahApps.Metro;component/Styles/Themes/Dark.Steel.xaml";

        private const string LightSteelPackUri =
            "pack://application:,,,/MahApps.Metro;component/Styles/Themes/Light.Steel.xaml";

        private static bool? _lastIsDark;

        /// <summary>
        /// Verifies merged slot 2 is a MahApps Steel theme (from XAML). Call once at startup.
        /// </summary>
        public static void EnsureThemeSlot(Application app)
        {
            var dictionaries = app.Resources.MergedDictionaries;
            if (dictionaries.Count <= ThemeDictionaryIndex)
            {
                throw new InvalidOperationException(
                    $"Expected at least {ThemeDictionaryIndex + 1} merged resource dictionaries (theme slot is index {ThemeDictionaryIndex}).");
            }

            var themeDict = dictionaries[ThemeDictionaryIndex];
            var s = themeDict.Source?.ToString() ?? string.Empty;
            if (!s.Contains("MahApps.Metro", StringComparison.OrdinalIgnoreCase)
                || !s.Contains("/Themes/", StringComparison.OrdinalIgnoreCase)
                || !s.Contains("Steel", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    $"Merged dictionary at index {ThemeDictionaryIndex} should be a MahApps Steel theme (pack URI). Actual source: \"{s}\".");
            }
        }

        public static void SetTheme(bool isDark)
        {
            var app = Application.Current;
            var dictionaries = app.Resources.MergedDictionaries;

            var newTheme = new ResourceDictionary
            {
                Source = new Uri(
                    isDark ? DarkSteelPackUri : LightSteelPackUri,
                    UriKind.Absolute),
            };

            dictionaries[ThemeDictionaryIndex] = newTheme;
            _lastIsDark = isDark;
        }

        public static bool IsDarkThemeActive()
        {
            if (_lastIsDark is bool cached)
            {
                return cached;
            }

            var app = Application.Current;
            var dictionaries = app.Resources.MergedDictionaries;
            if (dictionaries.Count <= ThemeDictionaryIndex)
            {
                return true;
            }

            var s = dictionaries[ThemeDictionaryIndex].Source?.ToString() ?? string.Empty;
            if (s.Length == 0)
            {
                return true;
            }

            return s.Contains("Dark.Steel", StringComparison.OrdinalIgnoreCase);
        }
    }
}
