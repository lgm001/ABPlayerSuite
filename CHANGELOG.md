# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Hamburger **options** strip: **Theme** toggles MahApps **Steel** base between dark and light (`Dark.Steel` / `Light.Steel` via `ThemeManager.Current.ChangeTheme`), and **Settings** placeholder entry at the bottom.
- **FluentIcons.Wpf** `SymbolIcon` for options: **WeatherMoon** when the app is in dark mode and **WeatherSunny** in light mode; **Settings** uses the `Settings` symbol.

### Changed

- **Theme** was removed from the main hamburger item list and moved into **`OptionsItemsSource`** above **Settings** so both sit at the bottom of the pane.

### Fixed

- **Theme toggle:** MahApps raises **`ItemInvoked`** for pane items (including options), not **`OptionsItemClick`** in this configuration, so the handler was switched to **`Menu.ItemInvoked`** with **`IsItemOptions`**.
- **Theme swap:** Removed the static **`Dark.Steel.xaml`** merge from `App.xaml` so **`ThemeManager.Current.ChangeTheme`** can replace the MahApps theme; the app now applies **Dark + Steel** once in **`App.OnStartup`**, then the window toggles **Dark** / **Light** + **Steel** at runtime.

## [0.1.0] - 2026-04-13

### Added

- .NET 9 WPF shell using MahApps.Metro `MetroWindow`, Hamburger navigation, Font Awesome menu icons, FluentIcons.Wpf package reference, and embedded JetBrains Mono for UI text (`Assets/Fonts/JetBrainsMono-Regular.ttf`).
- `Assets/Styles/Styles.xaml` dashboard palette brushes (`Dashboard.TextPrimary`, accent colours, panel background).

### Changed

- **Main window layout (complete):** `HamburgerMenu` is fit to the window by giving it the full remaining horizontal space. The outer shell uses a `Grid` with `ColumnDefinition` widths `Auto` then `*`, with **`HamburgerMenu` placed only in the star column** (`Grid.Column="1"`) so the internal `SplitView` can measure and animate the pane correctly (avoids width stuck when the pane opens).
- Shell content (intro copy, `ContentFrame`, footer line) lives inside **`HamburgerMenu.Content`** so it participates in the control’s content region rather than competing in a separate `Auto`-sized column.
- `OpenPaneLength="280"` set explicitly on `HamburgerMenu` for a stable open pane width.
- Repository `.gitignore` excludes `Assets/Fonts/*.ttc` (large optional font bundles not referenced by `ABPlayerSuite.csproj`); keep them locally if you use them.
