# WinWatch — Design

## Purpose

A lightweight, always-available clock that floats on the Windows 11 desktop like the
old desktop gadgets: no window chrome, movable, resizable, adjustable opacity, and a
digital / analog face switch. The analog face follows the reference image: dark bezel,
light dial with a soft radial gradient, Arabic numerals 1–12, minute ticks and two thin
hands — no second hand.

## Scope (v1)

### In scope

- **Floating widget window** — borderless, transparent, optional "always on top",
  draggable with the left mouse button, position and size remembered between runs.
- **Two faces**
  - **Digital** — `HH:mm` (24 h) or `H:mm` (12 h), large, centered.
  - **Analog** — dark bezel, light dial, 1–12 numerals, minute ticks, hour + minute
    hands only. The minute hand rotates smoothly (seconds are folded into the angle),
    the hour hand follows minutes.
- **Settings** (right-click the widget → *Settings…*)
  - Face: Digital / Analog
  - Theme: Light / Dark / Neon
  - Transparency (window opacity 20 %–100 %)
  - Window width (160–800 px)
  - Window height (160–800 px)
  - Always on top: on / off
  - 24-hour format: on / off
  - Changes apply live to the widget.
- **Persistence** — `%APPDATA%\WinWatch\settings.json` stores face, theme,
  opacity, size, topmost, 12/24 h, and window position. Corrupt/missing file falls
  back to defaults.
- **Exit** — right-click → *Exit* (the widget does not appear in the taskbar).

### Out of scope (not requested)

- Date, day of week, world clocks, alarms, timers.
- Seconds hand / seconds display.
- Click-through mode, custom colour pickers beyond the three themes, tray icon,
  auto-start at login, packaging/installer.

## Architecture

```
WinWatch.sln
src/
  WinWatch.Core/             # pure logic, no WPF — unit tested
    ClockMath.cs             # hand angles for a DateTime
    TimeFormatter.cs         # 24h / 12h text
    WidgetSettings.cs        # persisted POCO
    SettingsStore.cs         # JSON load/save (path injectable)
  WinWatch/                  # WPF app (net8.0-windows)
    App.xaml(.cs)
    MainWindow.xaml(.cs)     # the widget itself
    ViewModels/ClockViewModel.cs
    Controls/AnalogClock.cs  # FrameworkElement.OnRender renderer
    Windows/SettingsWindow.xaml(.cs)
tests/
  WinWatch.Tests/            # xUnit over WinWatch.Core
docs/                        # rendered previews of the analog face
```

Rationale for splitting `WinWatch.Core`: it keeps the testable logic free of WPF,
so `dotnet test` runs fast and headless, and the UI project stays a thin shell.

## Analog rendering details (matches the reference)

- `DrawingContext` in `OnRender`, everything scales from `min(ActualWidth, ActualHeight)`.
- Bezel: solid dark ring ≈ 8 % of the outer radius.
- Dial: `RadialGradientBrush` from a light inner colour to a slightly darker rim,
  gradient origin offset toward the upper-left for a soft highlight.
- Ticks: 60 marks; every 5th is longer/thicker (hour marks).
- Numerals: 1–12 on a radius of ≈ 74 % of the dial, `Segoe UI`, sized ≈ 19 % of the dial.
- Hands: thin rounded strokes; minute ≈ 87 % of the dial, hour ≈ 56 %; short
  counterweight tails; small centre cap.
- No second hand.

The three palettes live in `AnalogClock.Palette`: Light (dark bezel, light dial, dark
grey hands), Dark (near-black dial, white hands), Neon (deep purple dial, cyan ticks and
numerals, magenta hands).

## Angle model

`angle = 0°` points up (12 o'clock), clockwise.

- `minuteAngle = minute * 6 + second * 0.1`
- `hourAngle   = (hour % 12) * 30 + minute * 0.5 + second * (0.5 / 60)`

Both formulas are unit tested (3:00 → 0°/90°, 6:30 → 195°, 12-hour wrap).

## Testing strategy

Pure logic is covered by xUnit tests in `tests/WinWatch.Tests`:

- `ClockMathTests` — hand angles, smooth minute hand, 12-hour wrap, 6:30 position.
- `TimeFormatterTests` — 24 h vs 12 h, midnight/noon edges, no seconds on the face.
- `SettingsStoreTests` — defaults when missing, round-trip, corrupt JSON fallback,
  directory creation, `%APPDATA%\WinWatch` default path.

The WPF project contains no business logic, so it needs no unit tests; the analog
renderer is checked visually through the previews in `docs/`.

## Build & run

```powershell
# unit tests
dotnet test tests/WinWatch.Tests/WinWatch.Tests.csproj

# build the widget
dotnet build src/WinWatch/WinWatch.csproj -c Release

# or build everything
dotnet build WinWatch.sln -c Release

# run
dotnet run --project src/WinWatch/WinWatch.csproj
```

Requires the .NET 8 SDK (pinned in `global.json`).

## Known follow-ups (backlog)

- Optional click-through / transparent-to-mouse.
- Tray icon with quick toggles.
- Auto-start at login.
- Custom accent colour beyond the three built-in themes.
