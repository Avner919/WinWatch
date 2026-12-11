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
  - **Digital** — `HH:mm` (24 h) or `H:mm` (12 h), large, centered, on a borderless
    light card that hugs the digits. In this mode the window is a wide strip whose
    height comes from the rendered text, so no empty space is left above or below.
  - **Analog** — dark bezel, light dial, 1–12 numerals, minute ticks, hour + minute
    hands only. The minute hand rotates smoothly (seconds are folded into the angle),
    the hour hand follows minutes.
- **Settings** (right-click the widget → *Settings…*)
  - Face: Digital / Analog
  - Transparency (window opacity 20 %–100 %)
  - Window size — a single side of the square window, 50–800 px
  - Always on top: on / off
  - 24-hour format: on / off — only meaningful for the digital face, disabled for analog
  - Changes apply live to the widget.
- **Persistence** — `%APPDATA%\WinWatch\settings.json` stores face, opacity, size,
  topmost, 12/24 h, and window position. The file is written after every drag and on
  exit, through a temporary neighbour so a crash never leaves it half-written; a
  corrupt/missing file falls back to defaults, and the old `WindowWidth`/`WindowHeight`
  keys are still read as the window size.
- **Single instance** — a named mutex guards the process: a second copy exits
  immediately, so two identical topmost widgets never fight over the desktop.
- **Exit** — right-click → *Exit* (the widget does not appear in the taskbar).

### Out of scope (not requested)

- Date, day of week, world clocks, alarms, timers.
- Seconds hand / seconds display.
- Click-through mode, custom colours or themes, tray icon, auto-start at login,
  packaging/installer.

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
- Bezel: solid dark ring ≈ 4 % of the outer radius.
- Dial: `RadialGradientBrush` from a light inner colour to a slightly darker rim,
  gradient origin offset toward the upper-left for a soft highlight.
- Markers: 60 small four-point stars on a track at ≈ 94 % of the dial radius, one per
  minute, after the reference dial.
- Numerals: 1–12 on a radius of ≈ 84 % of the dial, `Comforter`, sized ≈ 19 % of the
  dial — the gap to the bezel is ≈ 10 % of the dial. Below a 120 px widget they are
  omitted entirely, because they would overlap.
- Hands: Breguet style after the reference — a slender blade of even width, a small
  hollow ring near the tip whose stroke matches the blade, and a hair-fine point beyond.
  Minute ≈ 90 % of the dial with the ring at 74 %, stopping just inside the star track;
  hour ≈ 71.5 % with the ring at 56.5 %, which keeps its tip clear of the numerals; short
  counterweight tails; small centre cap.
- No second hand.

The face always uses the light palette from the reference image, defined in
`AnalogClock.Palette.Create()`: dark bezel, light dial, dark grey ticks, numerals and
hands.

## Digital face

- A `Border` with the dial colour (`#F6F6F6`) and no border stroke, rounded at 5 % of
  the width; the digits are `#1A1A1A` in `Comforter`. The card height is computed once
  per size from the widest time, so it never changes while the widget runs; Comforter has
  old-style figures, so the ink of individual times shifts by a few pixels inside that
  fixed card.
- The window is resized to the card: width = `Window size`, height = the height of the
  painted digits plus 2 px above and 4 px below, so there is no empty band around the
  time.
- The font is fitted to the widest time (`23:59`) within 84 % of the card width: that
  keeps the digits clear of the rounded corners, prevents clipping and keeps the size
  stable when the hour goes from one digit to two.
- The whole card is the drag surface and the right-click menu opens anywhere on it.

## Fonts

Both dials draw their digits in **Comforter** (a calligraphic face). The font is embedded
in the application — `src/WinWatch/Fonts/Comforter-Regular.ttf` is listed as a `<Resource>`
and referenced through `Typography.DigitTypeface`, the single source of truth used by both
the analog numerals and the digital card. It therefore works on machines where the font is
not installed. License: SIL Open Font License 1.1, text in `Fonts/OFL.txt`.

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
  directory creation, ignored unknown keys, `%APPDATA%\WinWatch` default path.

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
- Custom colours beyond the built-in light palette.
