# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] - 2026-04-13

### Added

- .NET 9 WPF shell using MahApps.Metro `MetroWindow`, Hamburger navigation, Font Awesome menu icons, FluentIcons.Wpf package reference, and embedded JetBrains Mono for UI text (`Assets/Fonts/JetBrainsMono-Regular.ttf`).
- `Assets/Styles/Styles.xaml` dashboard palette brushes (`Dashboard.TextPrimary`, accent colours, panel background).

### Changed

- **Main window layout (complete):** `HamburgerMenu` is fit to the window by giving it the full remaining horizontal space. The outer shell uses a `Grid` with `ColumnDefinition` widths `Auto` then `*`, with **`HamburgerMenu` placed only in the star column** (`Grid.Column="1"`) so the internal `SplitView` can measure and animate the pane correctly (avoids width stuck when the pane opens).
- Shell content (intro copy, `ContentFrame`, footer line) lives inside **`HamburgerMenu.Content`** so it participates in the control’s content region rather than competing in a separate `Auto`-sized column.
- `OpenPaneLength="280"` set explicitly on `HamburgerMenu` for a stable open pane width.
- Repository `.gitignore` excludes `Assets/Fonts/*.ttc` (large optional font bundles not referenced by `ABPlayerSuite.csproj`); keep them locally if you use them.
