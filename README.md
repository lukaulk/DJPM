# DJPM - .NET MAUI Desktop (Windows)

A desktop app for DJs to create, edit, and manage local setlists with modern MVVM architecture.

## Tech
- .NET 8, .NET MAUI (WinUI target)
- MVVM with CommunityToolkit.Mvvm
- Local JSON storage, optional M3U export
- TagLib# for audio metadata

## Features
- Create/edit/delete setlists (name, description, genre, BPM, tags)
- Ordered tracks with metadata (title, artist, duration, BPM, key, path)
- Save as JSON to `%USERPROFILE%\Documents\Lukaubeats\SetLists` (+ backups)
- Export to `.m3u`
- Detect removable drives
- Basic views: Dashboard, Editor, Import, Settings

## Build
```bash
# from repo root
 dotnet build
```

## Run (Windows desktop)
```bash
# run Windows target
 dotnet build DJPM.App -f net8.0-windows10.0.19041.0
 dotnet run --project DJPM.App -f net8.0-windows10.0.19041.0
```

## Tests
```bash
 dotnet test
```

## Project structure
- `DJPM.Core`: Models, Services (File, Metadata, Drive, Export), Repository (JSON)
- `DJPM.App`: MAUI app, DI in `MauiProgram.cs`, Pages + ViewModels, Styles
- `DJPM.Tests`: xUnit tests

## Notes
- Audio preview is stubbed; integrate a Windows audio backend if needed
- JSON schema version: `schemaVersion` on `SetList`
- Internationalization hooks can be added via resource dictionaries
