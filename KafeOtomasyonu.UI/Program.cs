using DataAccessLayer;
using Microsoft.EntityFrameworkCore;
using KafeOtomasyonu.UI;
using Microsoft.AspNetCore.Authentication.Cookies; // ?? Yeni eklendi

var builder = WebApplication.CreateBuilder(args);

// 1. SERVÝSLERÝ KAYIT ET
// --------------------------------------------------
builder.Services.AddControllersWithViews();

// SQL Baðlantýsý
builder.Services.AddDbContext<KafeContext>();

// SignalR Kaydý
builder.Services.AddSignalR();

// ?? LOGIN SÝSTEMÝ (Cookie Authentication) KAYDI
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index"; // Giriþ yapmamýþ kiþiyi buraya atar
        options.LogoutPath = "/Login/LogOut"; // Çýkýþ yolu
        options.AccessDeniedPath = "/Login/Index"; // Yetkisi olmayaný buraya atar
        options.Cookie.Name = "KafeGirisCookie"; // Tarayýcýdaki çerez adý
    });

// SESSION (Oturum) Desteði
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// --------------------------------------------------
var app = builder.Build();

// 2. ARA YAZILIMLAR (SIRALAMA ÇOK KRÝTÝK!)
// --------------------------------------------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ?? ÖNCE SESSION
app.UseSession();

// ?? ÇOK KRÝTÝK SIRALAMA: Önce Kimlik Doðrula (Sen Kimsin?), Sonra Yetki Ver (Nereye Girebilirsin?)
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers(); // Eðer yoksa mutlaka ekle, yönlendirmeleri (Route) aktif eder

// 3. ADRESLERÝ HARÝTALAMA (HUB VE SAYFALAR)
// --------------------------------------------------

app.MapHub<SiparisHub>("/siparisHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}"); // ?? Baþlangýç sayfasýný Login yaptýk

app.Run();