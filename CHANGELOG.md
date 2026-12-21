# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [1.5.0.0] - 2026-12-21

### Changed
- Windows uses the WinForms UI again. macOS and Linux keep the Avalonia UI.
- In the WinForms UI, the result is recalculated when a variable's type or the comma replacement setting changes.

### Added
- Expression recall, in both the WinForms and Avalonia UIs. In the expression editor, the Up and Down arrow keys step through the expressions calculated earlier. The expression being typed is kept and comes back after the newest entry. An expression calculated twice in a row is stored once.
- In the WinForms UI, variable rows can be deleted.

### Fixed
- Decimal results are formatted correctly.
- The UI stays responsive while a calculation runs.
- The expression editor has focus when the app starts.

## [1.4.1.0] - 2026-11-13

### Added
- The app is published as a single executable.
- The window has a default and a minimum size.

### Changed
- Better handling of the variable grid.

## [1.4.0.0] - 2026-11-13

### Changed
- The WinForms UI was replaced with Avalonia.
- Calculation and result formatting moved into the UI-independent Calculator.Core library.
- Only English resources are included in the build output.

### Added
- Unit tests for Calculator.Core.

## [1.3.0.0] - 2026-11-13

### Changed
- Moved to .NET 10. Calculations are now compiled with Roslyn.

## [1.2.2.0] - 2026-11-13

### Added
- An "Always on top" checkbox.
- Hex, binary and char output for the edge values of `long` and `char`.

### Changed
- Comma replacement happens only when there is a digit on both sides of the comma, so functions with several arguments can be called.
- Calculations run in a temporary AppDomain that is unloaded afterwards. Compiled assemblies no longer pile up in memory, and no DLLs are left in the temp folder.
- The binary view of `char` results shows all 16 bits.
- The maximize button is disabled.

### Fixed
- Several crashes.
- `b()` rejects empty or invalid binary input instead of returning a wrong value.

## [1.2.1.0] - 2026-11-11

- First version in this repository.
