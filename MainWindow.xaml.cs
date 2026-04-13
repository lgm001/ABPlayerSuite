using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls;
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

        /// <summary>Skips path-suggest work when the path is set programmatically (browse, pick list).</summary>
        private bool _suppressPathSuggest;

        private CancellationTokenSource? _pathSuggestCts;
        private int _pathSuggestSeq;

        /// <summary>1 while a library scan is in progress (prevents overlapping scans).</summary>
        private int _libraryScanBusy;

        public ObservableCollection<BookMetadata> LibraryPreviewItems { get; } = new();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += OnLoaded;
            Menu.OptionsItemClick += Menu_OnOptionsItemClick;
            PreviewKeyDown += MainWindow_OnPreviewKeyDown;
        }

        private void MainWindow_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if ((Keyboard.Modifiers & ModifierKeys.Alt) != ModifierKeys.Alt)
                return;

            var isD = e.Key == Key.D || (e.Key == Key.System && e.SystemKey == Key.D);
            if (!isD)
                return;

            PathSuggestPopup.IsOpen = false;
            LibraryPathTextBox.Focus();
            LibraryPathTextBox.SelectAll();
            e.Handled = true;
        }

        private async void LibraryPathTextBox_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (_suppressPathSuggest)
                return;

            _pathSuggestCts?.Cancel();
            _pathSuggestCts?.Dispose();
            _pathSuggestCts = new CancellationTokenSource();
            var token = _pathSuggestCts.Token;
            var mySeq = Interlocked.Increment(ref _pathSuggestSeq);
            var snapshot = LibraryPathTextBox.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(snapshot))
            {
                PathSuggestPopup.IsOpen = false;
                return;
            }

            try
            {
                var suggestions = await Task.Run(() => EnumeratePathSuggestions(snapshot, token), token).ConfigureAwait(true);

                if (token.IsCancellationRequested || mySeq != Volatile.Read(ref _pathSuggestSeq))
                    return;
                if (!string.Equals(LibraryPathTextBox.Text, snapshot, StringComparison.Ordinal))
                    return;

                if (suggestions.Count > 0)
                {
                    PathSuggestList.ItemsSource = suggestions;
                    PathSuggestList.SelectedIndex = 0;
                    PathSuggestPopup.IsOpen = true;
                }
                else
                {
                    PathSuggestPopup.IsOpen = false;
                }
            }
            catch (OperationCanceledException)
            {
                // cancelled or task aborted
            }
        }

        private static List<string> EnumeratePathSuggestions(string text, CancellationToken token)
        {
            var list = new List<string>(24);
            if (!TryResolveSearchDirectory(text, out var directory, out var prefix))
                return list;

            try
            {
                foreach (var entry in Directory.EnumerateFileSystemEntries(directory))
                {
                    token.ThrowIfCancellationRequested();
                    var name = Path.GetFileName(entry);
                    if (string.IsNullOrEmpty(prefix) ||
                        name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                        list.Add(entry);
                    if (list.Count >= 20)
                        break;
                }
            }
            catch (Exception)
            {
                // Access denied, path too long, etc.
            }

            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        /// <summary>Maps the current textbox text to a directory to enumerate and a filename prefix to filter.</summary>
        private static bool TryResolveSearchDirectory(string text, out string directory, out string namePrefix)
        {
            directory = "";
            namePrefix = "";
            text = text.Trim();
            if (string.IsNullOrEmpty(text))
                return false;

            if (text.EndsWith(Path.DirectorySeparatorChar) || text.EndsWith(Path.AltDirectorySeparatorChar))
            {
                if (Directory.Exists(text))
                {
                    directory = text;
                    namePrefix = "";
                    return true;
                }
            }

            var parent = Path.GetDirectoryName(text);
            var leaf = Path.GetFileName(text);
            if (!string.IsNullOrEmpty(parent) && Directory.Exists(parent))
            {
                directory = parent;
                namePrefix = leaf;
                return true;
            }

            var root = Path.GetPathRoot(text);
            if (!string.IsNullOrEmpty(root) && Directory.Exists(root))
            {
                var trimmed = text.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var rootTrim = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                if (string.Equals(trimmed, rootTrim, StringComparison.OrdinalIgnoreCase))
                {
                    directory = root;
                    namePrefix = "";
                    return true;
                }
            }

            return false;
        }

        private void LibraryPathTextBox_OnLostFocus(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(
                () =>
                {
                    if (!PathSuggestPopup.IsOpen)
                        return;
                    if (PathSuggestPopup.IsKeyboardFocusWithin)
                        return;
                    PathSuggestPopup.IsOpen = false;
                },
                DispatcherPriority.Background);
        }

        private void LibraryPathTextBox_OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!PathSuggestPopup.IsOpen || PathSuggestList.Items.Count == 0)
                return;

            switch (e.Key)
            {
                case Key.Escape:
                    PathSuggestPopup.IsOpen = false;
                    e.Handled = true;
                    return;
                case Key.Down:
                    PathSuggestList.SelectedIndex =
                        PathSuggestList.SelectedIndex < PathSuggestList.Items.Count - 1
                            ? PathSuggestList.SelectedIndex + 1
                            : 0;
                    PathSuggestList.ScrollIntoView(PathSuggestList.SelectedItem);
                    e.Handled = true;
                    return;
                case Key.Up:
                    PathSuggestList.SelectedIndex =
                        PathSuggestList.SelectedIndex > 0
                            ? PathSuggestList.SelectedIndex - 1
                            : PathSuggestList.Items.Count - 1;
                    PathSuggestList.ScrollIntoView(PathSuggestList.SelectedItem);
                    e.Handled = true;
                    return;
                case Key.Enter:
                case Key.Tab:
                    if (PathSuggestList.SelectedItem is string pick)
                        CommitPickedPath(pick);
                    e.Handled = true;
                    return;
            }
        }

        private void PathSuggestList_OnPreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount > 1)
                return;
            if (FindParentListBoxItem(e.OriginalSource as DependencyObject) is { Content: string path })
            {
                CommitPickedPath(path);
                e.Handled = true;
            }
        }

        private void PathSuggestList_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (FindParentListBoxItem(e.OriginalSource as DependencyObject) is { Content: string path })
            {
                CommitPickedPath(path);
                e.Handled = true;
            }
        }

        private static ListBoxItem? FindParentListBoxItem(DependencyObject? o)
        {
            while (o != null && o is not ListBoxItem)
                o = VisualTreeHelper.GetParent(o);
            return o as ListBoxItem;
        }

        private void CommitPickedPath(string path)
        {
            _suppressPathSuggest = true;
            try
            {
                LibraryPathTextBox.Text = path;
                PathSuggestPopup.IsOpen = false;
                LibraryPathTextBox.CaretIndex = LibraryPathTextBox.Text.Length;
            }
            finally
            {
                _suppressPathSuggest = false;
            }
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
            {
                _suppressPathSuggest = true;
                try
                {
                    LibraryPathTextBox.Text = dlg.SelectedPath;
                    PathSuggestPopup.IsOpen = false;
                }
                finally
                {
                    _suppressPathSuggest = false;
                }
            }
        }

        private async void StartScan_Click(object sender, RoutedEventArgs e)
        {
            if (Interlocked.CompareExchange(ref _libraryScanBusy, 1, 0) != 0)
                return;

            var raw = LibraryPathTextBox.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(raw))
            {
                Interlocked.Exchange(ref _libraryScanBusy, 0);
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
                Interlocked.Exchange(ref _libraryScanBusy, 0);
                System.Windows.MessageBox.Show(
                    $"Invalid path:\n{ex.Message}",
                    "Scan library",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (!Directory.Exists(fullPath))
            {
                Interlocked.Exchange(ref _libraryScanBusy, 0);
                System.Windows.MessageBox.Show(
                    $"Folder not found:\n{fullPath}",
                    "Scan library",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            BtnStartScan.IsEnabled = false;
            try
            {
                ScanWaitOverlay.Visibility = Visibility.Visible;
                ScanWaitFlipper.IsFlipping = true;

                Book book;
                try
                {
                    book = await Task.Run(() =>
                    {
                        var scanner = new BookScan(fullPath);
                        scanner.Scan();
                        return scanner.Result;
                    }).ConfigureAwait(true);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show(
                        ex.Message,
                        "Scan failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                LibraryPreviewItems.Clear();
                foreach (var file in book.Files)
                    LibraryPreviewItems.Add(MetadataFromBookFile(file, book.Album));
            }
            finally
            {
                ScanWaitFlipper.IsFlipping = false;
                ScanWaitOverlay.Visibility = Visibility.Collapsed;
                BtnStartScan.IsEnabled = true;
                Interlocked.Exchange(ref _libraryScanBusy, 0);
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
