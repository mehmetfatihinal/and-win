# and-win

Android cihazdan gelen arama bildirimlerini yerel ağ üzerinden Windows masaüstü bildirimine (Toast Notification) dönüştüren C# / .NET 8 sunucu projesi.

## Yapı

- `WindowsServer/` — ASP.NET Core tabanlı Windows sunucu uygulaması (`Program.cs`, `WindowsSunucu.csproj`, `Dockerfile`, `appsettings.json`)
- Sunucu yerel IP adresini algılar ve `9090` portu üzerinden istekleri dinler.

## Çalıştırma

```bash
cd WindowsServer
dotnet run
```

Not: Proje `CommunityToolkit.WinUI.Notifications` kullandığı için Windows hedef platformu (`net8.0-windows10.0.19041.0`) gerektirir.
