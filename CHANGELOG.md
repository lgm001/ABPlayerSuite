# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- **Library scan:** embedded artwork from tags via **`ATL.Track.EmbeddedPictures`** ( **`PictureInfo.PictureData`** + **`PictureInfo.MimeType`** ), preferring **front cover** when present; **`BookFile.CoverImage`** / **`CoverMimeType`** flow into **`BookMetadata`** and **`BookViewControl`** decodes with a **MIME-aware** **`BitmapDecoder`** path, then WIC sniff / **`BitmapImage`** fallback.

### Changed

### Fixed

## [1.1.0] - 2026-04-13

### Added

- **`PlayerTransportBar`** user control: minimalist **icon-only** transport row (Font Awesome: previous, rewind, play, fast-forward, next, playlist, info) with **tooltips**, **MahApps-themed** strip (`Media.TransportBarBackground` / `Media.TransportSliderTrack` in `Styles.xaml`, bound to **`MahApps.Colors.Gray9`** and **`Accent4`** via `DynamicResource`), **rounded** container, **Slider** with elapsed / remaining labels, and title / subtitle for now playing.
- Main shell **HamburgerMenu** content hosts the player bar **above** the footer caption.
- Hamburger **options** strip: **Theme** toggles MahApps **Steel** base between dark and light using **ControlzEx** **`ThemeManager.Current.ChangeTheme(Application.Current, baseColor, "Steel")`** (same approach as [MahAppsMetroThemesSample](https://github.com/punker76/code-samples#mahappsmetro-themes)), and **Settings** placeholder entry at the bottom.
- **FluentIcons.Wpf** `SymbolIcon` for options: **WeatherMoon** when the app is in dark mode and **WeatherSunny** in light mode; **Settings** uses the `Settings` symbol.
- **`BookViewControl`** MahApps-aligned tile chrome: **`BookView.*`** brushes in `Styles.xaml` (card, border, cover placeholder, **Accent4** footer band, hover overlay), text and play pill tied to **`MahApps.Brushes`** / accent ramp.
- **`MetroWindow.TitleTemplate`** using embedded **Not Just Groovy**; additional embedded font keys in **`App.xaml`** (**SGr Iosevka** variants); **`ABPlayerSuite.csproj`** embeds **`Assets/Fonts/*.ttf`** and **`*.ttc`**.
- **`ABPlayerSuite.csproj`**: **`Version` / `AssemblyVersion` / `FileVersion`** **1.1.0** for the release.

### Changed

- **Theme** was removed from the main hamburger item list and moved into **`OptionsItemsSource`** above **Settings** so both sit at the bottom of the pane.
- **`HamburgerMenu`**: **`OpenPaneLength`** reduced from **280** to **180** so the open navigation pane is not wider than the labels need.

### Fixed

- **Theme toggle (repeat click):** With **`ItemInvoked`**, choosing **Theme** left **`SelectedOptionsItem`** on that row, so invoking the same option again did not run — light → dark appeared “stuck”. The handler now uses **`OptionsItemClick`** and **`Dispatcher.BeginInvoke`** clears **`Menu.SelectedOptionsItem`** after a theme change so every click runs.
- **Theme swap:** Removed custom **`ThemeManagerEx`** merged-dictionary index assignment. **`App.xaml`** uses normal MahApps merges only (no **`x:Key`** / **`x:Name`** on merged theme dictionaries — those are invalid or misleading there). Runtime theme uses **`ThemeManager.Current.ChangeTheme`** from **ControlzEx** (MahApps [themes sample](https://github.com/punker76/code-samples#mahappsmetro-themes)); **`App.OnStartup`** calls **`ChangeTheme(this, BaseColorDark, "Steel")`** after **`base.OnStartup`** to align with the manager.

## [0.1.0] - 2026-04-13

### Added

- .NET 9 WPF shell using MahApps.Metro `MetroWindow`, Hamburger navigation, Font Awesome menu icons, FluentIcons.Wpf package reference, and embedded JetBrains Mono for UI text (`Assets/Fonts/JetBrainsMono-Regular.ttf`).
- `Assets/Styles/Styles.xaml` dashboard palette brushes (`Dashboard.TextPrimary`, accent colours, panel background).

### Changed

- **Main window layout (complete):** `HamburgerMenu` is fit to the window by giving it the full remaining horizontal space. The outer shell uses a `Grid` with `ColumnDefinition` widths `Auto` then `*`, with **`HamburgerMenu` placed only in the star column** (`Grid.Column="1"`) so the internal `SplitView` can measure and animate the pane correctly (avoids width stuck when the pane opens).
- Shell content (intro copy, `ContentFrame`, footer line) lives inside **`HamburgerMenu.Content`** so it participates in the control’s content region rather than competing in a separate `Auto`-sized column.
- `OpenPaneLength="280"` set explicitly on `HamburgerMenu` for a stable open pane width.
- Repository `.gitignore` excludes `Assets/Fonts/*.ttc` (large optional font bundles not referenced by `ABPlayerSuite.csproj`); keep them locally if you use them.
