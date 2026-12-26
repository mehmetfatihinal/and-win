# and-win

C# / .NET 8 server project that forwards incoming Android call notifications over a local network as Windows desktop Toast Notifications.

## Structure

- `WindowsServer/` — ASP.NET Core Windows server application (`Program.cs`, `WindowsSunucu.csproj`, `Dockerfile`, `appsettings.json`)
- Automatically detects the local IP address and listens for incoming requests on port `9090`.

## Running

```bash
cd WindowsServer
dotnet run
```

Note: Because this project uses `CommunityToolkit.WinUI.Notifications`, it targets Windows (`net8.0-windows10.0.19041.0`).
