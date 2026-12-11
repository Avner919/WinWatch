# WinWatch

A floating clock widget for Windows 11, built with **C# / WPF**.

![WinWatch analog face](docs/preview-light.png)

- Borderless, transparent widget that floats over the desktop.
- **Digital** or **analog** face — switchable live.
- Analog face: dark bezel, light dial, Arabic numerals, minute ticks and two thin
  hands — no second hand.
- Digital face: large `HH:mm` in 24-hour or 12-hour form, on a borderless light card
  that hugs the digits — in this mode the window becomes a wide strip.
- Live settings: face, transparency, window size (50–800 px), always-on-top,
  12/24-hour format (digital face only).
- Remembers its size, position and settings between runs; only one copy runs at a time.

## Requirements

- Windows 10 or 11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) — the version is
  pinned in `global.json`

## Build

```powershell
dotnet build WinWatch.sln -c Release
```

## Run

```powershell
dotnet run --project src/WinWatch/WinWatch.csproj
```

## Test

```powershell
dotnet test tests/WinWatch.Tests/WinWatch.Tests.csproj
```

The tests cover the pure core logic: hand angles, time formatting and settings
persistence. They need no Windows desktop session.

## Using the widget

- **Drag** with the left mouse button to move it.
- **Right-click → Settings…** to open the settings window (changes apply instantly).
- **Right-click → Exit** to close it.

Settings are stored in `%APPDATA%\WinWatch\settings.json`. A missing or corrupt file
falls back to the defaults, so the widget always starts.

## Project layout

| Path | Description |
|------|-------------|
| `src/WinWatch.Core/` | Pure logic (hand angles, time formatting, settings persistence) — unit tested |
| `src/WinWatch/` | WPF application (widget window, analog renderer, settings window) |
| `tests/WinWatch.Tests/` | xUnit tests for the core library |
| `docs/` | Rendered preview of the analog face |
| `DESIGN.md` | Design document |

## License

MIT
