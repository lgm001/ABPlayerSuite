using System;
using System.Windows;
using System.Windows.Threading;
using ABPlayerSuite.Models;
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
            Menu.OptionsItemClick += Menu_OnOptionsItemClick;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            WorkspaceSampleBook.Book = new BookMetadata
            {
                Title = "Make Room! Make Room!",
                Author = "Harry Harrison",
                Narrator = "Sample narrator",
                MediaType = "m4b",
                Duration = TimeSpan.FromHours(8) + TimeSpan.FromMinutes(34),
                CoverImage = null,
            };

            _themeToggleIcon = FindThemeToggleSymbol();
            var theme = ThemeManager.Current.DetectTheme(Application.Current);
            _isDarkTheme = theme?.BaseColorScheme != ThemeManager.BaseColorLight;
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

        private void Menu_OnOptionsItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is not HamburgerMenuIconItem item)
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
            var app = Application.Current;
            if (_isDarkTheme)
            {
                ThemeManager.Current.ChangeTheme(app, ThemeManager.BaseColorDark, "Steel");
            }
            else
            {
                ThemeManager.Current.ChangeTheme(app, ThemeManager.BaseColorLight, "Steel");
            }

            SyncThemeToggleIcon();

            // Clear options selection so the same row (e.g. Theme) stays clickable every time. HamburgerMenu's
            // ItemInvoked path only fires when selection changes; OptionsItemClick is used here, but clearing
            // avoids the pane staying stuck on one highlighted options item.
            Dispatcher.BeginInvoke(
                () => Menu.SelectedOptionsItem = null,
                DispatcherPriority.Background);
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
