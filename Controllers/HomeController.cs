/* ~/Controllers/HomeController.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly LMSdbContext _context; // LMSdbContext Package Manager Console-da aparılmış Scaffolding nəticəsində yaranmış və EF Core ilə DB arasında əlaqəni təmin edən class-dır, içində DB-dəki cədvəlləri təmsil edən DbSet-lər var. _context LMSdbContext-ə aid field-dir (field class daxilində, metodlardan kənarda birbaşa elan olunan və class-ın bütün metodlarında əlçatan olan variable-dır, onu var ilə elan etmək olmaz; local variable bir metod daxilində elan olunan və yalnız orada əlçatan olan variable-dır, onu var ilə elan etmək olar; parameter metod/konstruktor mötərizəsində elan olunan və yalnız orada əlçatan olan variable-dır, onu var ilə elan etmək olmaz); readonly bu field-ə yalnız elan olunduğu yerdə və ya konstruktor daxilində dəyər verməyə icazə verir, başqa yerdə dəyər verilməsinə imkan vermir; private bu field-in bu class-dan başqa hardasa əlçatan olmasının qarşısını alır.

        public HomeController(LMSdbContext context) // Hər HTTP sorğusu gələndə ASP.NET Core HomeController konstruktorunun LMSdbContext object-i istədiyini görür. Program.cs-dəki Dependency Injection sətri konstruktorun bu tələbi üçün bir LMSdbContext object-i yaradıb konstruktora ötürür, nəticədə LMSdbContext object-ini new ilə yaratmağa ehtiyac qalmır (LMSdbContext object-i hər sorğu üçün bir dəfə yaradılır (scoped)). context parametri ancaq konstruktorun içində yaşayır, onu action-larda istifadə edə bilmək üçün o class səviyyəsində olan bir field-də saxlanılır, yəni _context-ə bərabər edilir.
        {
            _context = context;
        }

        [HttpGet] // [HttpGet] bu action-ın yalnız HTTP GET sorğularına cavab verdiyini bildirir. GET sorğusu məlumatı oxumaq/göstərmək üçündür (DB-də dəyişiklik etmir), POST isə form-dan gələn məlumatları serverə göndərib DB-də dəyişiklik etmək üçündür (POST form məlumatlarını web tətbiqinə göndərir, DB-də dəyişikliyi isə controller edir).
        // async sözü metod daxilində await istifadə etməyə imkan verir, await DB-ə göndərilən sorğuların cavabını gözləyərkən tətbiqin başqa sorğulara da xidmət göstərə bilməsinə imkan verir. Task sözü action-ın ən sonda bir nəticə qaytaracağını, IActionResult sözü bu actionın fərqli tiplərdə nəticələr (View, NotFound və s.) qaytara biləcəyini bildirir.
        public async Task<IActionResult> HomeIndex(int? categoryId, int? authorId, int page = 1, string? search = null)
        {
            // Bir səhifədə göstəriləcək maksimum kitab sayı:
            int pageSize = 21;

            // Səhifə nömrəsinin 1-dən kiçik olmasının və Skip()-ə mənfi dəyər düşməsinin qarşısı alınır:
            if (page < 1)
            {
                page = 1;
            }

            // Sidebara gələcək kateqoriyalar:
            ViewBag.Categories = await _context.TblCategories.AsNoTracking().OrderBy(c => c.CategoryName).Select(c => new CategoryVM
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName
            }).ToListAsync();
            // ViewBag Controller base class-ının property-sidir və ViewData[""] ilə TempData[""] kimi o da Controller-lərlə View-lar arasında məlumat ötürmək üçün istifadə olunur. Bu sətirdə Sidebar üçün kateqoriyalar DB-dən gətirilir və ViewBag-ə yazılır.
            // EF Core default olaraq DB-dən gətirdiyi hər entity-ni izləyir ki, həmin entity dəyişdirildikdə SaveChanges() zamanı nəyin dəyişdiyini bilsin. Bu izləmə əlavə yaddaş və CPU istifadə edir. AsNoTracking() EF Core-a "bu məlumatlar yalnız oxunacaq, ona görə də, onları izləmə" deyir, nəticədə entity izlənmir, sorğu daha sürətli olur və yaddaşa daha az yük düşür.
            // OrderBy() siyahını artan sıra ilə düzür, ThenBy() birinci dəyər eyni olanda ikinciyə görə düzür. OrderByDescending() azalan sıra ilə düzür.
            // Select() hər elementi başqa formaya çevirən LINQ metodudur və onun sayəsində EF Core yalnız lazım olan dataları DB-dən (TblCategory entity-sindən) gətirir və müvafiq CategoryVM property-lərinə verir. Bu kod sətirində View-ya entity yox, ViewModel getdiyi üçün DB-in strukturu birbaşa View-ya sızmır.
            // ToListAsync() SQL sorğusunu DB-ə göndərir, DB-in verdiyi cavabın (yəni göndərilmiş sorğunun nəticəsinin) bütün sətirlərini oxuyur və onları List<T>-yə yığıb qaytarır, yəni sorğunu icra edir. Async olması o deməkdir ki, DB göndərilmiş sorğuya cavab verənə qədər digər sorğular bloklanmır, serverin başqa sorğulara xidmət göstərməsinə imkan verilir.
            // async Action-da DB-ə göndərilən hər bir sorğu bir nəticə qaytaracaq olan Task-dır, await bu Task-ın tamamlanmasını gözləyir, eyni zamanda DB-dən cavab gələnədək tətbiqin başqa sorğuları emal etməsinə də imkan verir (çünki cavabın gəlməsi müəyyən müddət tələb edə bilər və bu müddət ərzində tətbiqin bloklanmasına imkan verilmir).

            // Sidebara gələcək müəlliflər:
            ViewBag.Authors = await _context.TblAuthors.AsNoTracking().OrderBy(a => a.AuthorName).ThenBy(a => a.AuthorSurname).Select(a => new AuthorVM
            {
                AuthorId = a.AuthorId,
                AuthorName = a.AuthorName,
                AuthorSurname = a.AuthorSurname
            }).ToListAsync();

            var books = _context.TblBooks.AsNoTracking();

            search = search?.Trim(); // Trim() mətnin əvvəlindəki və sonundakı boşluqları silir, ortadakılara toxunmur. search? null gələrsə Trim() çağırılmır və nəticə null qalır.
            if (!string.IsNullOrWhiteSpace(search))
            {
                books = books.Where(b => b.BookName.Contains(search) || b.BookIsbn.Contains(search));
            }

            // Bir kateqoriya seçilibsə yalnız həmin kateqoriyaya aid kitablar qalır:
            if (categoryId.HasValue)
            {
                books = books.Where(b => b.Categories.Any(c => c.CategoryId == categoryId.Value));
            } // Where() yalnız şərtə uyğun elementləri saxlayır. int? tipində HasValue dəyərin olub-olmadığını bildirir, Value isə həmin dəyəri verir. Any() siyahıda şərti ödəyən elementin olub-olmadığını yoxlayan LINQ metodudur.

            // Bir müəllif seçilibsə yalnız həmin müəllifə aid kitablar qalır:
            if (authorId.HasValue)
            {
                books = books.Where(b => b.Authors.Any(a => a.AuthorId == authorId.Value));
            }

            // Kitabların ümumi sayı və ümumi səhifə sayı:
            int totalBooks = await books.CountAsync(); // CountAsync() elementlərin sayını DB-dən gətirir.
            int totalPages = (int)Math.Ceiling(totalBooks / (double)pageSize); // Bu sətirdə kitabların ümumi sayına və bir səhifədə göstəriləcək maksimum kitab sayına əsasən ümumilikdə neçə səhifənin lazım olduğu tapılır. Math.Ceiling() ədədi yuxarı tam ədədə yuvarlaqlaşdırır və ona verilən tipə əsasən double və ya decimal qaytarır (burada double qaytarır). Bu sətirdə Math.Ceiling()-in qarşısında yazılan (int) explicit casting əməliyyatıdır və Math.Ceiling()-in qaytardığı double tipində olan ədədi int tipinə çevirir. pageSize-ın qabağında (double) yazılıb ki bölmənin nəticəsi də double olsun (çünki int / int bölməsində kəsr hissə atılır) və Math.Ceiling() onu yuxarı tam ədədə yuvarlaqlaşdıraraq qaytarsın, nəticədə bütün kitabların yerləşəcəyi qədər səhifə yaransın, heç bir kitab itməsin.

            // Mövcud olmayan sonrakı səhifəyə keçidin və Skip()-ə həddindən böyük dəyər düşməsinin qarşısı alınır:
            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            // Yalnız cari səhifəyə aid kitablar ViewModelə çevrilir:
            var bookList = await books.OrderByDescending(b => b.BookCreatedDate).ThenByDescending(b => b.BookId).Skip((page - 1) * pageSize).Take(pageSize).Select(b => new BookVM
            {
                BookId = b.BookId,
                BookName = b.BookName,
                BookIsbn = b.BookIsbn,
                BookFineAmount = b.BookFineAmount,
                Authors = b.Authors.ToList(),
                CurrentImagePath = b.TblBookImages.OrderBy(i => i.ImageSortOrder).Select(i => i.ImagePath).FirstOrDefault()
            }).ToListAsync();
            // Skip() siyahının əvvəlindən başlayaraq ona verilən sayda elementi yox sayan, qalanını qaytaran LINQ metodudur, onun düzgün işləməsi üçün əvvəlcə (Skip()-dən əvvəl) sıralama (OrderBy()) olmalıdır. Skip()-in iqnor edəcəyi element sayını müəyyən edən hesablama ((page - 1) * pageSize) cari səhifədən əvvəlki səhifələrdə olan bütün elementləri (kitabları) iqnor edir və qalan elementləri qaytarır. Take() qalan elementlərdən ona verilən say qədərini götürür. Beləliklə yalnız cari səhifənin kitabları alınır.

            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SelectedAuthorId = authorId;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(bookList); // Action bookList object-ini View-ya göndərir. Bu object View-nun istifadə etdiyi modelə aid object-dir (View-nun @model-i olan List<BookVM> tipindədir).
        }

        // GET: Home/BookDetails/5
        [HttpGet]
        public async Task<IActionResult> BookDetails(int id)
        {
            var book = await _context.TblBooks.AsNoTracking().Include(b => b.TblBookImages).Include(b => b.Authors).Include(b => b.Categories).FirstOrDefaultAsync(b => b.BookId == id); // Include() əlaqəli cədvəlin məlumatlarını da eyni sorğuda gətirir. FirstOrDefaultAsync() şərtə uyğun ilk elementi qaytarır, şərti ödəyən heç nə tapılmasa data type-ın default dəyərini (burada null, int olsa idi 0) qaytarır.

            if (book == null)
            {
                return NotFound(); // NotFound() Controller base class-ının metodudur və "HTTP 404 (Not Found)" qaytarır.
            }

            var model = new BookVM
            {
                BookId = book.BookId,
                BookName = book.BookName,
                BookIsbn = book.BookIsbn,
                BookAbout = book.BookAbout,
                BookFineAmount = book.BookFineAmount,
                TblBookImages = book.TblBookImages.OrderBy(i => i.ImageSortOrder).ToList(),
                Authors = book.Authors.ToList(),
                Categories = book.Categories.ToList()
            };

            // Hazırda icarədə olan (qaytarılmamış) kitabların sayı:
            int activeBorrows = await _context.TblBorrows.CountAsync(b => b.BookId == id && b.BorrowReturnDate == null);

            // Ümumi kitab sayı icarədəkilərdən çoxdursa kitab stokda var:
            ViewBag.InStock = book.BookStockQuantity > activeBorrows;

            return View(model);
        }

        // GET: Home/Error (Program.cs-dəki UseExceptionHandler xəta baş verəndə bu səhifəni açır)
        public IActionResult Error()
        {
            return View();
        }
    }
}
