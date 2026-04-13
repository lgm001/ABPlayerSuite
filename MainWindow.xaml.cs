using System.Windows;
using ControlzEx.Theming;
using FluentIcons.Common;
using FluentIcons.Wpf;
using MahApps.Metro.Controls;

namespace ABPlayerSuite
{
    public partial class MainWindow : MetroWindow
    {
        private SymbolIcon? _themeToggleIcon;
        private bool _isDarkTheme = true;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Menu.ItemInvoked += Menu_OnItemInvoked;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _themeToggleIcon = FindThemeToggleSymbol();
            var detected = ThemeManager.Current.DetectTheme(Application.Current);
            if (detected is { } theme)
            {
                _isDarkTheme = theme.BaseColorScheme != ThemeManager.BaseColorLight;
            }

            SyncThemeToggleIcon();
        }

        private SymbolIcon? FindThemeToggleSymbol()
        {
            if (Menu.OptionsItemsSource is not HamburgerMenuItemCollection options)
            {
                return null;
            }

            foreach (var entry in options)
            {
                if (entry is HamburgerMenuIconItem item && Equals(item.Tag, "ThemeToggle"))
                {
                    return item.Icon as SymbolIcon;
                }
            }

            return null;
        }

        private void Menu_OnItemInvoked(object sender, HamburgerMenuItemInvokedEventArgs e)
        {
            if (!e.IsItemOptions || e.InvokedItem is not HamburgerMenuIconItem item)
            {
                return;
            }

            if (Equals(item.Tag, "ThemeToggle"))
            {
                ToggleApplicationTheme();
            }
            else if (Equals(item.Tag, "SettingsPage"))
            {
                // Reserved for settings navigation / dialog.
            }
        }

        private void ToggleApplicationTheme()
        {
            _isDarkTheme = !_isDarkTheme;
            ApplyMahAppsSteelTheme(_isDarkTheme);
            SyncThemeToggleIcon();
        }

        private static void ApplyMahAppsSteelTheme(bool dark)
        {
            var app = Application.Current;
            if (dark)
            {
                ThemeManager.Current.ChangeTheme(app, ThemeManager.BaseColorDark, "Steel");
            }
            else
            {
                ThemeManager.Current.ChangeTheme(app, ThemeManager.BaseColorLight, "Steel");
            }
        }

        private void SyncThemeToggleIcon()
        {
            if (_themeToggleIcon is null)
            {
                return;
            }

            _themeToggleIcon.Symbol = _isDarkTheme ? Symbol.WeatherMoon : Symbol.WeatherSunny;
        }
    }
}
