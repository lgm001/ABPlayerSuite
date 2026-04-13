using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using ABPlayerSuite.Library;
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

        public ObservableCollection<BookMetadata> LibraryPreviewItems { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += OnLoaded;
            Menu.OptionsItemClick += Menu_OnOptionsItemClick;
        }

        private static BookMetadata MetadataFromBookFile(BookFile file, string? bookAlbum)
        {
            var path = file.FilePath ?? string.Empty;
            var ext = (Path.GetExtension(path)).TrimStart('.').ToLowerInvariant();
            var title = !string.IsNullOrWhiteSpace(file.Title)
                ? file.Title!
                : Path.GetFileNameWithoutExtension(path);
            return new BookMetadata
            {
                Title = title,
                Album = !string.IsNullOrWhiteSpace(file.Album) ? file.Album : bookAlbum,
                Author = file.Artist,
                MediaType = string.IsNullOrEmpty(ext) ? null : ext,
                Duration = file.Duration,
                FilePath = path,
                CoverImage = file.CoverImage,
                CoverMimeType = file.CoverMimeType,
            };
        }

        private void BrowseLibraryFolder_Click(object sender, RoutedEventArgs e)
        {
            using var dlg = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select the audiobook library folder to scan.",
                UseDescriptionForTitle = true,
            };

            var current = LibraryPathTextBox.Text?.Trim();
            if (!string.IsNullOrEmpty(current))
            {
                try
                {
                    var probe = Path.GetFullPath(current);
                    dlg.SelectedPath = Directory.Exists(probe) ? probe : Path.GetDirectoryName(probe) ?? current;
                }
                catch
                {
                    dlg.SelectedPath = current;
                }
            }

            if (dlg.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                return;

            if (!string.IsNullOrWhiteSpace(dlg.SelectedPath))
                LibraryPathTextBox.Text = dlg.SelectedPath;
        }

        private void StartScan_Click(object sender, RoutedEventArgs e)
        {
            var raw = LibraryPathTextBox.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(raw))
            {
                System.Windows.MessageBox.Show(
                    "Select a folder first (Browse …), or type a path in the box.",
                    "Scan library",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(raw);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Invalid path:\n{ex.Message}",
                    "Scan library",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!Directory.Exists(fullPath))
            {
                System.Windows.MessageBox.Show(
                    $"Folder not found:\n{fullPath}",
                    "Scan library",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            try
            {
                var scanner = new BookScan(fullPath);
                scanner.Scan();
                var book = scanner.Result;
                LibraryPreviewItems.Clear();
                foreach (var file in book.Files)
                    LibraryPreviewItems.Add(MetadataFromBookFile(file, book.Album));
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    ex.Message,
                    "Scan failed",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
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
