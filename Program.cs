/* Program.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Entities;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authentication.Cookies; // CookieAuthenticationDefaults: tətbiqdə Cookie Authentication istifadə etməyə imkan verir.
using Microsoft.AspNetCore.Identity; // IPasswordHasher və PasswordHasher (şifrələrin hash-lənməsi) buradadır.
using Microsoft.AspNetCore.Mvc; // AutoValidateAntiforgeryTokenAttribute buradadır.
using Microsoft.EntityFrameworkCore; // UseSqlServer() buradadır.

// Program.cs tətbiq işə düşəndə icra olunan ilk fayldır və iki hissədən ibarətdir:
// 1) Servislərin qeydiyyatı: tətbiqin istifadə edəcəyi class-lar (DbContext, şifrə hasher-i və s.) siyahıya əlavə olunur.
// 2) Sorğu emalı ardıcıllığı (middleware): brauzerdən gələn hər sorğunun hansı addımlardan, hansı sıra ilə keçəcəyi təyin olunur.

// 1. SERVİSLƏRİN QEYDİYYATI

var builder = WebApplication.CreateBuilder(args); // Tətbiqi qurmaq üçün builder object-i yaradılır, appsettings.json kimi konfiqurasiya faylları da avtomatik oxunur.

// Qeydiyyatdan keçən servisləri ASP.NET Core Dependency Injection vasitəsilə lazım olan yerə (məsələn controller konstruktoruna) özü ötürür.
// Servisin ömrü üç cür ola bilər: AddSingleton (bütün tətbiq üçün bir object), AddScoped (hər HTTP sorğusu üçün bir object), AddTransient (hər istəkdə yeni object).

// Controller və View (MVC) dəstəyi əlavə olunur:
builder.Services.AddControllersWithViews(options =>
{
    // Qlobal filtr: məlumat dəyişdirən sorğularda (POST və s.) anti-forgery token avtomatik yoxlanılır, GET sorğularında yoxlanılmır.
    // Buna görə hər POST action-ına [ValidateAntiForgeryToken] yazmaq məcburi deyil, yazılması isə problem yaratmır.
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Model binding zamanı ASP.NET Core-un özünün ingilis dilində yazdığı standart xəta mesajları var. Formdan sahəyə dəyər gəlmədikdə göstərilən mesaj Azərbaycan dilinə dəyişdirilir.
    // _ => "..." lambda-dır: mesajı qaytaran funksiyanın parametri lazım olmadığı üçün _ yazılıb.
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustNotBeNullAccessor(_ => "Bu sahə doldurulmalıdır!");
});

// Şəkil faylları ilə işləyən öz servisimiz (Services qovluğu). IImageStore istənəndə ImageStore object-i verilir.
// Singleton olduğu üçün tətbiq işlədiyi müddətdə yalnız bir object yaradılır və bütün sorğular onu paylaşır.
builder.Services.AddSingleton<IImageStore, ImageStore>();

// DB ilə işləmək üçün DbContext (AddDbContext onu default olaraq Scoped qeydiyyatdan keçirir, yəni hər sorğu üçün yeni LMSdbContext object-i yaradılır):
builder.Services.AddDbContext<LMSdbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("appconnection")); // options.UseSqlServer tətbiqə SQL Server istifadə ediləcəyini bildirir, GetConnectionString SQL Server bağlantısını appsettings.json faylındakı ConnectionStrings-də olan appconnection dəyərindən götürür.
});

// Tətbiq üçün Authentication (kimlik yoxlaması) üsulu olaraq Cookie Authentication seçilir:
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(x =>
{
    // Daxil olmayan istifadəçi [Authorize] ilə qorunan səhifəyə girmək istəyəndə yönləndiriləcəyi səhifə:
    x.LoginPath = "/Login/SignIn";

    // Cookie-nin adı:
    x.Cookie.Name = "LibraryLogin";

    // Admin olmayan istifadəçi /Admin/... ünvanına girmək istəyəndə /Home/HomeIndex-ə yönləndirilir:
    x.AccessDeniedPath = "/Home/HomeIndex";
});

// Şifrələrin hash-lənməsi və yoxlanması üçün servis. Controller konstruktorunda IPasswordHasher<TblUser> istənəndə PasswordHasher<TblUser> object-i verilir (Scoped: hər sorğu üçün bir object):
builder.Services.AddScoped<IPasswordHasher<TblUser>, PasswordHasher<TblUser>>();

// Gecikmiş icarələr üçün cərimələri avtomatik yaradan və yeniləyən arxa plan servisi:
builder.Services.AddHostedService<OverdueFineService>();

// Qeydiyyatdan keçirilmiş servislər əsasında tətbiq yaradılır:
var app = builder.Build();

// 2. SORĞU EMALI ARDICILLIĞI (MIDDLEWARE)
// Gələn hər sorğu aşağıdakı middleware-lərdən yuxarıdan aşağıya sıra ilə keçir. Sıra vacibdir, məsələn UseAuthentication mütləq UseAuthorization-dan əvvəl olmalıdır.

// Development mühitindən kənarda (yəni canlı tətbiqdə) xəta səhifəsi və HSTS aktivləşdirilir:
if (!app.Environment.IsDevelopment())
{
    // Gözlənilməz xəta baş verdikdə istifadəçiyə texniki detalları göstərmək əvəzinə açılacaq səhifə:
    app.UseExceptionHandler("/Home/Error");

    // HSTS brauzerə bu sayta bundan sonra yalnız HTTPS ilə qoşulmağı bildirir.
    app.UseHsts();
}

app.UseHttpsRedirection(); // HTTP sorğularını HTTPS-ə yönləndirir.

app.UseStaticFiles(); // wwwroot daxilindəki statik fayllara (CSS, JS, şəkillər) brauzerdən giriş imkanı verir.

app.UseRouting(); // Gələn sorğunun URL-inə uyğun olaraq hansı Controller/Action-ın çağırılacağını müəyyən edir.

app.UseAuthentication(); // Sorğudakı cookie-ni oxuyub istifadəçini müəyyən edir (kimdir?) və User property-sini doldurur.

app.UseAuthorization(); // İstifadəçi müəyyən olunandan sonra onun səhifəyə giriş icazəsinin olub-olmadığını yoxlayır ([Authorize] və rol yoxlamaları).

app.MapStaticAssets(); // Build zamanı tapılan statik fayllar üçün endpoint-lər yaradır (fayllar optimallaşdırılmış şəkildə təqdim olunur).

app.MapControllers(); // [Route] kimi atributlarla göstərilmiş yolları aktivləşdirir.

// Area route (Admin paneli): {area:exists} URL-in birinci hissəsinin mövcud area adı olmasını tələb edir (məsələn /Admin/Main/MainAdminIndex).
// Controller və action yazılmasa Main/MainAdminIndex açılır, {id?} isə ixtiyaridir. Area-dakı controller-lərin üzərində [Area("Admin")] atributu olmalıdır.
app.MapControllerRoute(name: "areas", pattern: "{area:exists}/{controller=Main}/{action=MainAdminIndex}/{id?}");

// Default route: URL-i controller/action/id hissələrinə bölür. Məsələn /Home/BookDetails/5 - HomeController.BookDetails(id: 5).
// Heç nə yazılmayanda (sayt ünvanı) Home/HomeIndex açılır. WithStaticAssets() bu route-u MapStaticAssets ilə birlikdə işləməyə uyğunlaşdırır (.NET şablonundan gəlir).
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=HomeIndex}/{id?}").WithStaticAssets();

app.Run(); // Tətbiqi işə salır və sorğuları dinləməyə başlayır, tətbiq dayandırılana qədər burada qalır.

/*
Qeyd: Context-i Package Manager Console-da aşağıdakı əmrlə scaffold edirəm:
Scaffold-DbContext "Server=(localdb)\MSSQLLocalDB;Database=LibraryManagementSystemDb;Integrated Security=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Data/Entities -ContextDir Data -Context LMSdbContext -DataAnnotations -Force

-Force mövcud faylların üzərinə yazır, ona görə LMSdbContext-ə əl ilə əlavə edilən hissələr (OnConfiguring və UseSqlOutputClause) scaffold-dan sonra yenidən əlavə olunmalıdır.
*/
