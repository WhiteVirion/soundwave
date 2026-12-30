# SoundWave

[Русский](README.md) · **English**

A Windows music library with per-user favorites. The server stores audio files and metadata. The WPF player retrieves audio over HTTP.

`WPF` · `.NET Framework 4.7.2` · `ASP.NET Core 8` · `SQLite` · `HTTP`

## Run on Windows

Install the .NET 8 SDK and .NET Framework 4.7.2 Developer Pack. Start the server and then the client in separate PowerShell windows at the repository root.

~~~powershell
dotnet run --project server/MusicServer --no-launch-profile
~~~

~~~powershell
dotnet run --project client/MusicClient
~~~

## First session

1. Register and sign in through the desktop app.
2. Upload your own MP3, search for its title and play it.
3. Select the heart icon and open favorites.

## Project layout

- [MusicClient](client/MusicClient) contains XAML views, view models and the HTTP client.
- [MusicServer](server/MusicServer) handles accounts, search, uploads and audio delivery via `GET /api/tracks/stream/{trackId}`.
- The local server listens on `http://127.0.0.1:5063`. Set `SOUNDWAVE_API_URL` to override the client address.

Use a fresh database for this local demo. The server keeps `music_uploads/` and `music_library.db` on your machine.
