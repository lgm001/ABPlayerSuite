using System;
using System.Windows;

namespace ABPlayerSuite
{
    /// <summary>
    /// Owns the MahApps Steel theme <see cref="ResourceDictionary"/>: it is inserted once (dark) when the
    /// application starts, then <see cref="Apply"/> replaces that slot by removing the known instance and
    /// inserting a new dictionary for the requested pack URI (WPF often clears <c>Source</c> after merge, so
    /// we keep a reference to the active dictionary instead of scanning by URI).
    /// </summary>
    internal static class MahAppsSteelTheme
    {
        /// <summary>Insert position: after Controls (0) and Fonts (1), before app overrides — matches <c>App.xaml</c>.</summary>
        private const int ThemeInsertIndex = 2;

        internal const string DarkSteelPackUri =
            "pack://application:,,,/MahApps.Metro;component/Styles/Themes/Dark.Steel.xaml";

        internal const string LightSteelPackUri =
            "pack://application:,,,/MahApps.Metro;component/Styles/Themes/Light.Steel.xaml";

        private static ResourceDictionary? _activeSteelTheme;
        private static bool? _sessionIsDark;

        /// <summary>Merge dark Steel once at startup (before main window). Idempotent.</summary>
        internal static void EnsureInitialDark(Application app)
        {
            if (_activeSteelTheme is not null)
            {
                return;
            }

            var merged = app.Resources.MergedDictionaries;
            _activeSteelTheme = new ResourceDictionary { Source = new Uri(DarkSteelPackUri, UriKind.Absolute) };
            merged.Insert(ThemeInsertIndex, _activeSteelTheme);
            _sessionIsDark = true;
        }

        internal static bool IsDarkThemeActive()
        {
            if (_sessionIsDark is bool cached)
            {
                return cached;
            }

            if (_activeSteelTheme?.Source is { } u)
            {
                var s = u.ToString();
                if (s.Length > 0)
                {
                    return s.Contains("Dark.Steel", StringComparison.OrdinalIgnoreCase);
                }
            }

            return true;
        }

        internal static void Apply(bool dark)
        {
            var app = Application.Current;
            if (_activeSteelTheme is null)
            {
                EnsureInitialDark(app);
            }

            var merged = app.Resources.MergedDictionaries;
            var idx = merged.IndexOf(_activeSteelTheme!);
            if (idx < 0)
            {
                _activeSteelTheme = new ResourceDictionary
                {
                    Source = new Uri(dark ? DarkSteelPackUri : LightSteelPackUri, UriKind.Absolute),
                };
                merged.Insert(Math.Min(ThemeInsertIndex, merged.Count), _activeSteelTheme);
            }
            else
            {
                merged.RemoveAt(idx);
                _activeSteelTheme = new ResourceDictionary
                {
                    Source = new Uri(dark ? DarkSteelPackUri : LightSteelPackUri, UriKind.Absolute),
                };
                merged.Insert(idx, _activeSteelTheme);
            }

            _sessionIsDark = dark;
        }
    }
}
