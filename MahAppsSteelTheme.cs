using System;
using System.Windows;

namespace ABPlayerSuite
{
    /// <summary>
    /// Swaps the MahApps Steel theme pack URI in <see cref="Application.Resources"/> merged dictionaries.
    /// After the first load, WPF often clears <see cref="ResourceDictionary.Source"/> on merged dicts, so we
    /// always replace the fixed slot defined in <c>App.xaml</c> (index 2: Controls, Fonts, theme, …) and track
    /// the last applied variant in-process.
    /// </summary>
    internal static class MahAppsSteelTheme
    {
        /// <summary>0=Controls, 1=Fonts, 2=Steel theme — must stay in sync with <c>App.xaml</c> merge order.</summary>
        private const int ThemeMergedDictionaryIndex = 2;

        internal const string DarkSteelPackUri =
            "pack://application:,,,/MahApps.Metro;component/Styles/Themes/Dark.Steel.xaml";

        internal const string LightSteelPackUri =
            "pack://application:,,,/MahApps.Metro;component/Styles/Themes/Light.Steel.xaml";

        private static bool? _sessionIsDark;

        internal static bool IsDarkThemeActive()
        {
            if (_sessionIsDark is bool cached)
            {
                return cached;
            }

            var merged = Application.Current.Resources.MergedDictionaries;
            if (ThemeMergedDictionaryIndex < merged.Count)
            {
                var s = merged[ThemeMergedDictionaryIndex].Source?.ToString() ?? string.Empty;
                if (s.Length > 0)
                {
                    return s.Contains("Dark.Steel", StringComparison.OrdinalIgnoreCase);
                }
            }

            return true;
        }

        internal static void Apply(bool dark)
        {
            _sessionIsDark = dark;

            var merged = Application.Current.Resources.MergedDictionaries;
            if (merged.Count <= ThemeMergedDictionaryIndex)
            {
                return;
            }

            var uri = new Uri(dark ? DarkSteelPackUri : LightSteelPackUri, UriKind.Absolute);
            var replacement = new ResourceDictionary { Source = uri };

            merged.RemoveAt(ThemeMergedDictionaryIndex);
            merged.Insert(ThemeMergedDictionaryIndex, replacement);
        }
    }
}
