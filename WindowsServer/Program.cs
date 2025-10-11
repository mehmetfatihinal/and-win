using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Sockets;
// Kütüphane adı güncellendi
using CommunityToolkit.WinUI.Notifications;

// 1. Web sunucusu oluşturucuyu başlat
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 2. Bilgisayarın yerel IP adresini bul
var host = Dns.GetHostEntry(Dns.GetHostName());
var ipAddress = host.AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
var port = "9090";

// 3. Kullanıcıya hangi adresi kullanacağını söyle
Console.WriteLine("***********************************************");
Console.WriteLine("Android Arama Bildirim Sunucusu Başlatıldı!");
if (ipAddress != null)
{
    Console.WriteLine($"Dinlenen Adres: http://{ipAddress}:{port}");
    Console.WriteLine("Android uygulamasına bu adresi girmeniz gerekiyor.");
}
else
{
    Console.WriteLine("Yerel IP adresi bulunamadı. Ağ bağlantınızı kontrol edin.");
}
Console.WriteLine("Uygulamayı kapatmak için bu pencereyi kapatabilirsiniz.");
Console.WriteLine("***********************************************");

// 4. "/notify" adresine gelen POST isteklerini dinle
app.MapPost("/notify", (CallNotification notification) =>
{
    Console.WriteLine($"--> Gelen Arama Bildirimi: {notification.Caller}");

    // Windows bildirimini (Toast Notification) oluştur ve göster
    new ToastContentBuilder()
        .AddText("Gelen Arama Var!")
        .AddText($"Arayan Numara: {notification.Caller}")
        .Show();

    return Results.Ok("Bildirim Windows'ta gösterildi.");
});

// 5. Sunucuyu tüm ağ arayüzlerinde (0.0.0.0) belirtilen portta çalıştır
app.Run($"http://0.0.0.0:{port}");


// Android'den gelen JSON verisinin C# karşılığı
public class CallNotification
{
    public string? Caller { get; set; }
}
