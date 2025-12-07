using Microsoft.EntityFrameworkCore;
using CeraKurumsal.Models; // Senin proje ve klasör adın

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabanı Bağlantısı
// Modellerin içindeki Context dosyasının adı neyse buraya onu yazıyoruz.
builder.Services.AddDbContext<CeraKalipProContext>();

// 2. MVC ve Gerekli Servisler
builder.Services.AddControllersWithViews();
builder.Services.AddSession(); // Oturum yönetimi
builder.Services.AddHttpContextAccessor(); // Tarayıcı hatasını önleyen kod

var app = builder.Build();

// Hata yönetimi
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();
app.UseSession(); // Session'ı aktif et

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();