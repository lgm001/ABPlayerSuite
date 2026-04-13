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
        private static readonly string[] LibraryPreviewFileNames =
        [
            "01. Dune.m4b",
            "01. House Atreides.m4b",
            "01. Paul of Dune.m4b",
            "01. The Butlerian Jihad.m4b",
            "02. Dune Messiah.m4b",
            "02. House Harkonnen.m4b",
            "02. The Machine Crusade.m4b",
            "02. The Winds of Dune.m4b",
            "03. Children of Dune.m4b",
            "03. House Corrino.m4b",
            "03. The Battle of Corrin.m4b",
            "04. God Emperor of Dune.m4b",
            "05. Heretics of Dune.m4b",
            "06. Chapterhouse_ Dune.m4b",
            "07. Hunters of Dune.m4b",
            "08. Sandworms of Dune.m4b",
            "Hunters of Dune.m4b",
            "Mentats of Dune.jpg",
            "Mentats of Dune Part 1.mp3",
            "Mentats of Dune Part 2.mp3",
            "Mentats of Dune Part 3.mp3",
            "Sandworms of Dune.m4b",
            "Sisterhood of Dune.m4b",
        ];

        private SymbolIcon? _themeToggleIcon;
        private bool _isDarkTheme = true;

        public ObservableCollection<BookMetadata> LibraryPreviewItems { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            foreach (var fileName in LibraryPreviewFileNames)
                LibraryPreviewItems.Add(CreatePreviewBook(fileName));

            Loaded += OnLoaded;
            Menu.OptionsItemClick += Menu_OnOptionsItemClick;
        }

        private static BookMetadata CreatePreviewBook(string fileName)
        {
            var ext = (Path.GetExtension(fileName) ?? ".m4b").TrimStart('.').ToLowerInvariant();
            var title = Path.GetFileNameWithoutExtension(fileName) ?? fileName;
            var minutes = Math.Abs(title.GetHashCode(StringComparison.Ordinal) % 1140) + 60;
            return new BookMetadata
            {
                Title = title,
                MediaType = ext,
                Duration = TimeSpan.FromMinutes(minutes),
                FilePath = $@"D:\Audiobooks\Dune Extended\{fileName}",
                CoverImage = null,
            };
        }

        private void StartScan_Click(object sender, RoutedEventArgs e)
        {
            const string path = @"D:\Media.Library\_Audiobooks\Frank Herbert\Dune - Audiobook Collection 2015";
            var scanner = new BookScan(path);
            scanner.Scan();
            var book = scanner.Result;
            MessageBox.Show(
                $"Scanned {book.Files.Count} files\nAlbum: {book.Album ?? "(none)"}",
                "Scan Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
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
