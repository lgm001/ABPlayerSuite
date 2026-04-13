using System;
using System.Windows;

namespace ABPlayerSuite
{
    internal static class MahAppsSteelTheme
    {
        internal const string DarkSteelPackUri =
            "pack://application:,,,/MahApps.Metro;component/Styles/Themes/Dark.Steel.xaml";

        internal const string LightSteelPackUri =
            "pack://application:,,,/MahApps.Metro;component/Styles/Themes/Light.Steel.xaml";

        internal static bool IsDarkThemeActive()
        {
            var dict = FindSteelThemeDictionary();
            var s = dict?.Source?.ToString() ?? string.Empty;
            return s.Contains("Dark.Steel", StringComparison.OrdinalIgnoreCase);
        }

        internal static void Apply(bool dark)
        {
            var merged = Application.Current.Resources.MergedDictionaries;
            var uri = new Uri(dark ? DarkSteelPackUri : LightSteelPackUri, UriKind.Absolute);
            var replacement = new ResourceDictionary { Source = uri };

            var existing = FindSteelThemeDictionary();
            if (existing is null)
            {
                var insertAt = 2;
                for (var i = 0; i < merged.Count; i++)
                {
                    var s = merged[i].Source?.ToString();
                    if (s is not null
                        && s.Contains("MahApps.Metro", StringComparison.OrdinalIgnoreCase)
                        && s.Contains("Fonts.xaml", StringComparison.OrdinalIgnoreCase))
                    {
                        insertAt = i + 1;
                        break;
                    }
                }

                merged.Insert(insertAt, replacement);
                return;
            }

            var index = merged.IndexOf(existing);
            merged.RemoveAt(index);
            merged.Insert(index, replacement);
        }

        private static ResourceDictionary? FindSteelThemeDictionary()
        {
            foreach (var d in Application.Current.Resources.MergedDictionaries)
            {
                var s = d.Source?.ToString();
                if (s is null)
                {
                    continue;
                }

                if (s.Contains("MahApps.Metro", StringComparison.OrdinalIgnoreCase)
                    && s.Contains("/Themes/", StringComparison.OrdinalIgnoreCase)
                    && s.Contains("Steel", StringComparison.OrdinalIgnoreCase))
                {
                    return d;
                }
            }

            return null;
        }
    }
}
