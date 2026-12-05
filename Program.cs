/* Program.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Entities;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authentication.Cookies; // Bu using direktivi tətbiqdə Cookie Authentication istifadə etməyə imkan verir.
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args); // Tətbiqin ilkin builder objecti

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Model binding zamanı formdakı Required sahəyə heç nə gəlmədikdə çıxan xəta mesajı Azərbaycan dilində:
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Bu sahə doldurulmalıdır!");
});

builder.Services.AddSingleton<IImageStore, ImageStore>();

// DB ilə işləmək üçün DbContext:
builder.Services.AddDbContext<LMSdbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("appconnection")); // options.UseSqlServer tətbiqə SQL Server istifadə ediləcəyini bildirir, GetConnectionString SQL Server bağlantısını appsettings.json faylındakı ConnectionStrings-də olan appconnection dəyərindən götürür.
});

// Tətbiq üçün Authentication (kimlik yoxlaması) üsulu olaraq Cookie Authentication seçilir:
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(x => {
    // Kimlik yoxlamasından keçməyən istifadəçi [Authorize] ilə qorunan səhifəyə daxil olmaq istədikdə yönləndiriləcəyi səhifə:
    x.LoginPath = "/Login/SignIn";

    // Cookienin adı:
    x.Cookie.Name = "LibraryLogin";
});

// İstifadəçi parollarının hash-lənməsi üçün servis:
builder.Services.AddScoped<IPasswordHasher<TblUser>, PasswordHasher<TblUser>>();

// builder objecti ilə çağırılmış servislər əsasında tətbiq yaradılır:
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) // Development mühitindən kənarda xəta səhifəsi və HSTS aktivləşdirilir:
{
    // Gözlənilməyən xətalar baş verdikdə açılacaq xəta səhifəsi:
    app.UseExceptionHandler("/Home/Error");

    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts(); // HSTS (HTTP Strict Transport Security) tətbiqlə brauzerin HTTPS vasitəsilə əlaqə saxlayacağını bildirir.
}

app.UseHttpsRedirection(); // Bu middleware HTTP sorğularını HTTPS-ə yönləndirir.

app.UseStaticFiles(); // Bu middleware sayəsində brauzer wwwroot daxilindəki static fayllara giriş imkanı əldə edir.

app.UseRouting(); // Bu middleware gələn sorğunun URL-inə uyğun olaraq hansı Controller/Action-ın çağırılacağını müəyyən edir.

app.UseAuthentication(); // Bu middleware HTTP request zamanı istifadəçinin kimliyini yoxlayıb Authentication Cookie məlumatlarını yazır.

app.UseAuthorization(); // İstifadəçinin kimliyi müəyyən edildikdən sonra tələb olunan icazələrə sahib olub-olmadığını yoxlayır.

app.MapStaticAssets(); // Build zamanı tapılan statik fayllar üçün müvafiq yollar yaradır.

app.MapControllers();

// Area route:
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Main}/{action=MainAdminIndex}/{id?}");

// Default route:
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=HomeIndex}/{id?}").WithStaticAssets();

app.Run();
