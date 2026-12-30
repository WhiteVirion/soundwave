# SoundWave

**Русский** · [English](README.en.md)

Музыкальная библиотека с клиентом для Windows. Сервер хранит файлы и метаданные, а плеер получает аудио по HTTP. У каждого пользователя есть своё избранное.

`WPF` · `.NET Framework 4.7.2` · `ASP.NET Core 8` · `SQLite` · `HTTP`

## Запуск

На Windows установите .NET 8 SDK и .NET Framework 4.7.2 Developer Pack. Запустите сервер, затем клиент в двух окнах PowerShell из корня проекта.

~~~powershell
dotnet run --project server/MusicServer --no-launch-profile
~~~

~~~powershell
dotnet run --project client/MusicClient
~~~

## Первый сеанс

1. Зарегистрируйтесь в клиенте и войдите в аккаунт.
2. Загрузите собственный MP3-файл. Найдите его по названию и запустите воспроизведение.
3. Нажмите на сердце и откройте избранное.

## Устройство проекта

- [MusicClient](client/MusicClient) содержит XAML-представления, модели представления и HTTP-клиент.
- [MusicServer](server/MusicServer) обслуживает регистрацию, поиск, загрузку и выдачу аудио через `GET /api/tracks/stream/{trackId}`.
- Сервер слушает `http://127.0.0.1:5063`. Переменная `SOUNDWAVE_API_URL` меняет адрес для клиента.

Это локальная демонстрация. Создайте новую базу при первом запуске. Файлы из `music_uploads/` и база `music_library.db` остаются на компьютере.
