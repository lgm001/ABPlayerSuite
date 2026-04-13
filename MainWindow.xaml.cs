using System.Windows;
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
            _isDarkTheme = MahAppsSteelTheme.IsDarkThemeActive();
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
            MahAppsSteelTheme.Apply(_isDarkTheme);
            SyncThemeToggleIcon();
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
