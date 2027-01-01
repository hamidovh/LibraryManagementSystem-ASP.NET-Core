/* ~/Areas/Admin/Controllers/BorrowsController.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Entities;
using LibraryManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // SelectListItem (dropdown-dakı bir seçimi təmsil edən class) buradadır.
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Areas.Admin.Controllers
{
    // Bu controller admin panelində icarələrin siyahısı (BorrowIndex), yeni icarə (BorrowCreate), son tarixin dəyişdirilməsi (BorrowEdit), kitabın qaytarılması (BorrowReturn) və icarənin silinməsi (BorrowDelete) üçündür.
    [Area("Admin")] // Controller-in Admin area-sına aid olduğunu bildirir, ona görə ünvanları /Admin/Borrows/... şəklində olur.
    [Authorize(Roles = "Admin")] // Roles = "Admin" o deməkdir ki, daxil olmaq kifayət deyil, cookie-dəki rol da "Admin" olmalıdır. Class-ın üstündə yazıldığı üçün içindəki bütün action-lara aiddir.
    public class BorrowsController : Controller
    {
        private readonly LMSdbContext _context;

        public BorrowsController(LMSdbContext context)
        {
            _context = context;
        }

        // GET: Admin/Borrows/BorrowIndex
        [HttpGet]
        // Parametrlərin qarşısındakı = "date_desc", = "", = 1 kimi yazılışlar default dəyərlərdir: URL-də (query string-də) həmin parametr göndərilməyibsə bu dəyər götürülür. sortOrder sıralama növü, status icarənin vəziyyətinə görə filtr, page səhifə nömrəsi, search axtarış mətnidir.
        public async Task<IActionResult> BorrowIndex(string sortOrder = "date_desc", string status = "", int page = 1, string? search = null)
        {
            // Bir səhifədə göstəriləcək maksimum icarə sayı:
            int pageSize = 20;

            // Səhifə nömrəsinin 1-dən kiçik olmasının qarşısı alınır:
            if (page < 1)
            {
                page = 1;
            }

            var now = DateTime.Now; // Bütün sorğuda eyni "indi" istifadə olunsun deyə bir dəfə götürülür.

            // AsQueryable() sorğunu IQueryable tipində saxlayır. IQueryable hələ DB-ə göndərilməmiş sorğu deməkdir: aşağıda ona şərt və sıralama addım-addım əlavə olunur, SQL isə yalnız nəticə istəniləndə (CountAsync, ToListAsync) göndərilir.
            var borrows = _context.TblBorrows.AsNoTracking().AsQueryable();

            search = search?.Trim();
            // string.IsNullOrEmpty() mətn null və ya boş ("") olduqda true qaytarır, ! isə "deyilsə" deməkdir. Yəni axtarış mətni yazılıbsa filtr tətbiq olunur.
            if (!string.IsNullOrEmpty(search))
            {
                // Ad və soyad arasına boşluq qoyularaq birləşdirilir ki, "Ad Soyad" şəklində axtarış da işləsin. || "və ya" deməkdir: istifadəçinin ad-soyadında, istifadəçi adında və ya kitabın adında axtarılan mətn varsa icarə siyahıda qalır. b.User.UserName kimi yazılışla əlaqəli cədvəlin sütununa müraciət olunur, EF Core lazım olan JOIN-i özü yazır (burada Include lazım deyil).
                borrows = borrows.Where(b => (b.User.UserName + " " + b.User.UserSurname).Contains(search) || b.User.UserUsername.Contains(search) || b.Book.BookName.Contains(search));
            }

            // Statusa görə filtr (active / overdue / returned (statusa görə filtr boşdursa bütün icarələr göstərilir)):
            // switch bir dəyişənin dəyərinə görə uyğun case blokunu işlədir. break həmin blokun bitdiyini bildirir və switch-dən çıxır. default heç bir case uyğun gəlməyəndə işləyir.
            switch (status)
            {
                case "active":
                    borrows = borrows.Where(b => b.BorrowReturnDate == null && b.BorrowDueDate >= now); // Qaytarılmayıb və son tarix hələ keçməyib. && "və" deməkdir, yəni hər iki şərt ödənilməlidir.
                    break;
                case "overdue":
                    borrows = borrows.Where(b => b.BorrowReturnDate == null && b.BorrowDueDate < now); // Qaytarılmayıb və son tarix artıq keçib.
                    break;
                case "returned":
                    borrows = borrows.Where(b => b.BorrowReturnDate != null); // Qaytarılma tarixi var, yəni qaytarılıb.
                    break;
                default:
                    status = ""; // URL-ə səhv dəyər yazılsa belə View-ya boş status gedir (filtr yoxdur).
                    break;
            }

            // Seçilmiş filtrə uyğun sıralama aparılır (default: yenidən köhnəyə):
            // ThenByDescending() ThenBy() kimidir, sadəcə ikinci dəyərə görə azalan sıra ilə düzür. BorrowId ikinci meyar kimi yazılıb ki, tarixləri eyni olan icarələrin sırası səhifədən səhifəyə dəyişməsin.
            switch (sortOrder)
            {
                case "date_asc": // Götürülmə tarixi: köhnədən yeniyə.
                    borrows = borrows.OrderBy(b => b.BorrowDate).ThenBy(b => b.BorrowId);
                    break;
                case "due_asc": // Son tarix: müddəti ən tez bitən yuxarıda.
                    borrows = borrows.OrderBy(b => b.BorrowDueDate).ThenBy(b => b.BorrowId);
                    break;
                case "due_desc": // Son tarix: müddəti ən gec bitən yuxarıda.
                    borrows = borrows.OrderByDescending(b => b.BorrowDueDate).ThenByDescending(b => b.BorrowId);
                    break;
                default: // Götürülmə tarixi: yenidən köhnəyə.
                    borrows = borrows.OrderByDescending(b => b.BorrowDate).ThenByDescending(b => b.BorrowId);
                    sortOrder = "date_desc";
                    break;
            }

            // Bütün icarələrin ümumi sayı və ümumi səhifə sayı:
            int totalBorrows = await borrows.CountAsync(); // Say axtarış və status filtrindən sonra hesablanır.
            int totalPages = (int)Math.Ceiling(totalBorrows / (double)pageSize);

            // Mövcud olmayan sonrakı səhifəyə keçidin qarşısı alınır:
            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            // Yalnız cari səhifəyə aid icarələr ViewModelə çevrilir:
            var borrowList = await borrows.Skip((page - 1) * pageSize).Take(pageSize).Select(b => new BorrowVM
            {
                BorrowId = b.BorrowId,
                UserId = b.UserId,
                BookId = b.BookId,
                BorrowDate = b.BorrowDate,
                BorrowDueDate = b.BorrowDueDate,
                BorrowReturnDate = b.BorrowReturnDate,
                UserFullName = b.User.UserName + " " + b.User.UserSurname,
                UserUsername = b.User.UserUsername,
                BookName = b.Book.BookName,
                BookIsbn = b.Book.BookIsbn,
                HasFine = b.TblFine != null, // Müqayisənin nəticəsi bool-dur: cərimə varsa true, yoxdursa false.
                FineAmount = b.TblFine != null ? b.TblFine.FineAmount : (decimal?)null // Cərimə varsa məbləği, yoxdursa null yazılır. (decimal?) null-u "null ola bilən decimal" tipinə çevirir ki, ternary operatorun hər iki tərəfi eyni tipə uyğun gəlsin.
            }).ToListAsync();

            // Məlumatlar Viewa ötürülür:
            ViewBag.SortOrder = sortOrder;
            ViewBag.Status = status;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalBorrows = totalBorrows;
            ViewBag.Search = search;

            return View(borrowList);
        }

        // Create səhifəsində istifadəçi və kitab siyahıları doldurulur (bütün istifadəçilər və yalnız stokda boş nüsxəsi olan kitablar):
        // Bu metod action deyil (private olduğu üçün URL ilə çağırıla bilmir). Eyni kod bir neçə yerdə lazım olduğu üçün ayrıca metoda çıxarılıb. Task (içində tip olmadan) metodun await ilə gözlənildiyini, amma dəyər qaytarmadığını bildirir.
        private async Task LoadUsersAndBooks()
        {
            // new { u.UserId, ... } anonim object-dir: ayrıca class yazmadan yalnız lazım olan sütunları saxlayır, property adları sütun adları ilə eyni olur.
            var users = await _context.TblUsers.AsNoTracking().OrderBy(u => u.UserName).ThenBy(u => u.UserSurname).Select(u => new { u.UserId, u.UserName, u.UserSurname, u.UserUsername }).ToListAsync();

            // SelectListItem dropdown-dakı bir seçimdir: Value formla göndərilən dəyər (ID), Text isə ekranda görünən yazıdır. $"..." yazılışında { } içindəki dəyişənin dəyəri mətnin içinə qoyulur. Value mətn (string) tipində olduğu üçün ID ToString() ilə mətnə çevrilir.
            ViewBag.Users = users.Select(u => new SelectListItem
            {
                Value = u.UserId.ToString(),
                Text = $"{u.UserName} {u.UserSurname} ({u.UserUsername})"
            }).ToList(); // Burada ToList() (Async olmadan) istifadə olunur, çünki users artıq yaddaşdadır və DB-ə yeni sorğu getmir.

            // Mövcud nüsxə sayı = stok miqdarı − hazırda icarədə olan nüsxələr:
            var books = await _context.TblBooks.AsNoTracking().OrderBy(b => b.BookName).Select(b => new
            {
                b.BookId,
                b.BookName,
                b.BookIsbn,
                Available = b.BookStockQuantity - b.TblBorrows.Count(x => x.BorrowReturnDate == null) // Count() şərtə uyğun elementlərin sayını verir: burada bu kitabın qaytarılmamış icarələri sayılır.
            }).ToListAsync();

            // Boş nüsxəsi olmayan (Available 0 olan) kitablar siyahıya düşmür:
            ViewBag.Books = books.Where(b => b.Available > 0).Select(b => new SelectListItem
            {
                Value = b.BookId.ToString(),
                Text = $"{b.BookName} (ISBN: {b.BookIsbn}) — stok miqdarı: {b.Available}"
            }).ToList();
        }

        // Kitabın qaytarılmalı olduğu son tarix həmin günün sonuna çevrilir (CK_tblBorrows_DueDate: BorrowDueDate >= BorrowDate olmalıdır, bugün icarəyə götürülmüş kitabın qaytarılmalı olduğu son tarix kimi də bu gün seçilərsə belə düzgün işləsin deyə):
        // static metod object-in field-lərindən (məsələn, _context-dən) istifadə etmir, yalnız ona verilən parametrlərlə işləyir.
        private static DateTime ToEndOfDay(DateTime date)
        {
            // date.Date saatı 00:00 edir, AddDays(1) növbəti günün 00:00-ına keçir, AddTicks(-1) isə ondan ən kiçik vaxt vahidini (1 tick = 100 nanosaniyə) çıxır. Nəticə seçilmiş günün 23:59:59.9999999 anıdır.
            return date.Date.AddDays(1).AddTicks(-1);
        }

        // Gecikmə günləri (kitabın qaytarılmalı olduğu son tarixdən sonrakı tam təqvim günləri):
        private static int CalculateLateDays(DateTime dueDate, DateTime returnDate)
        {
            return Math.Max(0, (returnDate.Date - dueDate.Date).Days);
        }

        // GET: Admin/Borrows/BorrowCreate
        [HttpGet]
        public async Task<IActionResult> BorrowCreate()
        {
            var model = new BorrowVM
            {
                BorrowDueDate = DateTime.Today.AddDays(14) // Default kitabın qaytarılmalı olduğu son tarix: 14 gün sonradır (formda dəyişdirilə bilər).
            };

            await LoadUsersAndBooks(); // Formdakı dropdown-lar doldurulur.
            return View(model);
        }

        // POST: Admin/Borrows/BorrowCreate
        // Alqoritm: əvvəlcə tarix yoxlanılır, sonra istifadəçi, kitab, boş nüsxə və təkrar icarə yoxlanılır, hamısı qaydasındadırsa icarə DB-ə yazılır.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrowCreate(BorrowVM model)
        {
            // default tipin ilkin dəyəridir, DateTime üçün 01.01.0001-dir. Tarix bu dəyərdədirsə deməli formdan tarix gəlməyib.
            if (model.BorrowDueDate == default)
            {
                ModelState.AddModelError(nameof(model.BorrowDueDate), "Kitabın qaytarılmalı olduğu son tarix daxil edilməlidir!");
            }
            else if (model.BorrowDueDate.Date < DateTime.Today) // DateTime.Today bugünkü tarixdir (saat 00:00).
            {
                ModelState.AddModelError(nameof(model.BorrowDueDate), "Kitabın qaytarılmalı olduğu son tarix keçmişdə ola bilməz!");
            }

            // Formda xəta varsa dropdown-lar yenidən doldurulur (ViewBag yalnız bir sorğu boyu yaşayır) və form göstərilir:
            if (!ModelState.IsValid)
            {
                await LoadUsersAndBooks();
                return View(model);
            }

            // İstifadəçi mövcud olmalıdır:
            bool userOk = await _context.TblUsers.AnyAsync(u => u.UserId == model.UserId);

            if (!userOk)
            {
                ModelState.AddModelError(nameof(model.UserId), "Seçilmiş istifadəçi mövcud deyil!");
            }

            // Kitab mövcud olmalıdır:
            var book = await _context.TblBooks.AsNoTracking().FirstOrDefaultAsync(b => b.BookId == model.BookId);

            if (book == null)
            {
                ModelState.AddModelError(nameof(model.BookId), "Seçilmiş kitab mövcud deyil!");
            }
            else
            {
                // Stokda boş nüsxə olmalıdır:
                int activeCount = await _context.TblBorrows.CountAsync(b => b.BookId == model.BookId && b.BorrowReturnDate == null); // CountAsync() mötərizədə şərt də qəbul edir: yalnız şərtə uyğun sətirlər sayılır.

                if (book.BookStockQuantity - activeCount <= 0)
                {
                    ModelState.AddModelError(nameof(model.BookId), "Bu kitabın hazırda boş nüsxəsi yoxdur!");
                }
            }

            // Eyni istifadəçi eyni kitabı eyni anda iki dəfə götürə bilməz (DB-də filtered UNIQUE index var):
            bool alreadyBorrowed = await _context.TblBorrows.AnyAsync(b => b.UserId == model.UserId && b.BookId == model.BookId && b.BorrowReturnDate == null);

            if (alreadyBorrowed)
            {
                ModelState.AddModelError(nameof(model.BookId), "Bu istifadəçi bu kitabı artıq icarəyə götürüb və hələ qaytarmayıb!");
            }

            if (!ModelState.IsValid)
            {
                await LoadUsersAndBooks();
                return View(model);
            }

            // Yeni TblBorrow entity-si yaradılır (BorrowDate DB-in default SYSDATETIME() dəyərini alır):
            var borrow = new TblBorrow
            {
                UserId = model.UserId,
                BookId = model.BookId,
                BorrowDueDate = ToEndOfDay(model.BorrowDueDate)
            };

            _context.TblBorrows.Add(borrow);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "İcarəni əlavə etmək mümkün olmadı! Bu istifadəçi bu kitabı artıq icarəyə götürmüş ola bilər.");
                await LoadUsersAndBooks();
                return View(model);
            }

            TempData["Success"] = "İcarə uğurla əlavə edildi!";
            return RedirectToAction(nameof(BorrowIndex));
        }

        // GET: Admin/Borrows/BorrowEdit/5 (yalnız kitabın qaytarılmalı olduğu son tarixi uzatmaq/dəyişmək mümkündür, istifadəçi və kitab dəyişmir)
        [HttpGet]
        public async Task<IActionResult> BorrowEdit(int? id) // id URL-in sonundakı rəqəmdir (route-dakı {id?}). int? olduğu üçün ünvanda ID yazılmasa null gəlir.
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrow = await _context.TblBorrows.AsNoTracking().Include(b => b.User).Include(b => b.Book).FirstOrDefaultAsync(b => b.BorrowId == id);

            if (borrow == null)
            {
                return NotFound();
            }

            // Qaytarılmış icarəni redaktə etmək olmaz:
            if (borrow.BorrowReturnDate != null)
            {
                TempData["Error"] = "Qaytarılmış icarəni redaktə etmək mümkün deyil!";
                return RedirectToAction(nameof(BorrowIndex));
            }

            return View(MapToVM(borrow));
        }

        // Entity-dən ViewModel yaradılır (User və Book Include olunmalıdır):
        private static BorrowVM MapToVM(TblBorrow borrow)
        {
            return new BorrowVM
            {
                BorrowId = borrow.BorrowId,
                UserId = borrow.UserId,
                BookId = borrow.BookId,
                BorrowDate = borrow.BorrowDate,
                BorrowDueDate = borrow.BorrowDueDate,
                BorrowReturnDate = borrow.BorrowReturnDate,
                UserFullName = borrow.User.UserName + " " + borrow.User.UserSurname,
                UserUsername = borrow.User.UserUsername,
                BookName = borrow.Book.BookName,
                BookIsbn = borrow.Book.BookIsbn,
                HasFine = borrow.TblFine != null, // TblFine Include olunmayıbsa (BorrowEdit-in GET-indəki kimi) null olur və HasFine false olur.
                FineAmount = borrow.TblFine?.FineAmount
            };
        }

        // İcarənin mövcud olub-olmadığını yoxlayan metod:
        private bool BorrowExists(int id)
        {
            return _context.TblBorrows.Any(b => b.BorrowId == id); // Any() AnyAsync()-in sinxron (await-siz) variantıdır.
        }

        // POST: Admin/Borrows/BorrowEdit/5
        // Alqoritm: icarə tapılır, yeni son tarix yoxlanılır və yazılır, sonra ödənilməmiş gecikmə cəriməsi yeni tarixə görə yenilənir və ya silinir.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrowEdit(int id, BorrowVM model)
        {
            // URL-dəki id ilə formdan gələn gizli BorrowId eyni olmalıdır, fərqlidirsə sorğu dəyişdirilib:
            if (id != model.BorrowId)
            {
                return NotFound();
            }

            // Burada AsNoTracking() yoxdur, çünki entity dəyişdiriləcək: EF Core onu izləyir və SaveChangesAsync() zamanı dəyişən sütunlar üçün UPDATE göndərir.
            var borrow = await _context.TblBorrows.Include(b => b.User).Include(b => b.Book).Include(b => b.TblFine).FirstOrDefaultAsync(b => b.BorrowId == id);

            if (borrow == null)
            {
                return NotFound();
            }

            if (borrow.BorrowReturnDate != null)
            {
                TempData["Error"] = "Qaytarılmış icarəni redaktə etmək mümkün deyil!";
                return RedirectToAction(nameof(BorrowIndex));
            }

            // Formu yenidən göstərmək üçün DB-dəki məlumatlar modelə yenidən doldurulur (POST zamanı bu sahələr formdan gəlmir):
            // Redisplay() local function-dur, yəni metodun içində elan olunmuş metoddur. Yalnız bu action-ın içində çağırıla bilir və onun variable-larından (borrow, model) birbaşa istifadə edir.
            IActionResult Redisplay()
            {
                model.UserId = borrow.UserId;
                model.BookId = borrow.BookId;
                model.BorrowDate = borrow.BorrowDate;
                model.BorrowReturnDate = borrow.BorrowReturnDate;
                model.UserFullName = borrow.User.UserName + " " + borrow.User.UserSurname;
                model.UserUsername = borrow.User.UserUsername;
                model.BookName = borrow.Book.BookName;
                model.BookIsbn = borrow.Book.BookIsbn;
                return View(model);
            }

            // UserId və BookId bu formda dəyişmir, ona görə onların validasiya xətaları nəzərə alınmır:
            ModelState.Remove(nameof(model.UserId));
            ModelState.Remove(nameof(model.BookId));

            if (model.BorrowDueDate == default)
            {
                ModelState.AddModelError(nameof(model.BorrowDueDate), "Kitabın qaytarılmalı olduğu son tarix daxil edilməlidir!");
            }
            else if (model.BorrowDueDate.Date < borrow.BorrowDate.Date)
            {
                ModelState.AddModelError(nameof(model.BorrowDueDate), "Kitabın qaytarılmalı olduğu son tarix onun icarəyə götürüldüyü tarixdən əvvəl ola bilməz!");
            }

            if (!ModelState.IsValid)
            {
                return Redisplay();
            }

            // Heç bir dəyişiklik edilməyibsə POST icra olunmur (DB-ə heç nə save edilmir) və Edit səhifəsində xəbərdarlıq mesajı göstərilir:
            if (borrow.BorrowDueDate.Date == model.BorrowDueDate.Date)
            {
                ModelState.AddModelError(string.Empty, "Heç bir dəyişiklik edilməyib!");
                return Redisplay();
            }

            borrow.BorrowDueDate = ToEndOfDay(model.BorrowDueDate);

            // Kitabın qaytarılmalı olduğu son tarix dəyişdiyi üçün ödənilməmiş gecikmə cəriməsi yenidən hesablanır, icarə artıq gecikmirsə cərimə silinir:
            if (borrow.TblFine != null && !borrow.TblFine.FineIsPaid && borrow.TblFine.FineReason == "Gecikir")
            {
                int lateDays = CalculateLateDays(borrow.BorrowDueDate, DateTime.Now); // Kitab hələ qaytarılmadığı üçün gecikmə indiki vaxta görə hesablanır.

                if (lateDays > 0)
                {
                    borrow.TblFine.FineAmount = lateDays * borrow.Book.BookFineAmount; // Gecikən gün sayı * kitabın günlük cəriməsi.
                }
                else
                {
                    _context.TblFines.Remove(borrow.TblFine); // Remove() entity-ni silinəcək kimi qeyd edir, DELETE sorğusu SaveChangesAsync() zamanı gedir.
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            // DbUpdateConcurrencyException yenilənəcək sətir DB-də tapılmayanda atılır (məsələn, başqa admin onu artıq silib). O, DbUpdateException-dan törəyir, ona görə onun catch bloku yuxarıda yazılmalıdır.
            catch (DbUpdateConcurrencyException)
            {
                if (!BorrowExists(id))
                {
                    TempData["Error"] = "Bu icarə artıq mövcud deyil (silinib)!";
                    return RedirectToAction(nameof(BorrowIndex));
                }
                throw; // İcarə hələ mövcuddursa səbəb başqadır, ona görə xəta gizlədilmir və yenidən atılır.
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Dəyişiklikləri yadda saxlamaq mümkün olmadı!";
                return RedirectToAction(nameof(BorrowEdit), new { id }); // new { id } yönləndirilən ünvana ID-ni əlavə edir (/Admin/Borrows/BorrowEdit/5).
            }

            TempData["Success"] = "Dəyişikliklər uğurla yadda saxlanıldı!";
            return RedirectToAction(nameof(BorrowIndex));
        }

        // GET: Admin/Borrows/BorrowReturn/5 (kitabın qaytarılmasını təsdiq səhifəsi, gecikmə və cərimə əvvəlcədən göstərilir)
        [HttpGet]
        public async Task<IActionResult> BorrowReturn(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrow = await _context.TblBorrows.AsNoTracking().Include(b => b.User).Include(b => b.Book).Include(b => b.TblFine).FirstOrDefaultAsync(b => b.BorrowId == id);

            if (borrow == null)
            {
                return NotFound();
            }

            if (borrow.BorrowReturnDate != null)
            {
                TempData["Error"] = "Bu icarə artıq qaytarılıb!";
                return RedirectToAction(nameof(BorrowIndex));
            }

            // Bu iki dəyər yalnız ekranda göstərilir, DB-ə heç nə yazılmır:
            var model = MapToVM(borrow);
            model.LateDays = CalculateLateDays(borrow.BorrowDueDate, DateTime.Now);
            model.FinePreview = model.LateDays * borrow.Book.BookFineAmount;

            return View(model);
        }

        // POST: Admin/Borrows/BorrowReturn/5
        // Alqoritm: qaytarılma tarixi yazılır, gecikmə hesablanır, gecikmə varsa cərimə yaradılır və ya məbləği yenilənir.
        // ActionName("BorrowReturn") bu metodun action adını təyin edir: C#-da metodun adı BorrowReturnConfirmed olsa da, ünvanı GET-dəki kimi BorrowReturn-dur.
        [HttpPost, ActionName("BorrowReturn")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrowReturnConfirmed(int id)
        {
            var borrow = await _context.TblBorrows.Include(b => b.Book).Include(b => b.TblFine).FirstOrDefaultAsync(b => b.BorrowId == id);

            if (borrow == null)
            {
                return NotFound();
            }

            // Eyni icarə iki dəfə qaytarıla bilməz:
            if (borrow.BorrowReturnDate != null)
            {
                TempData["Error"] = "Bu icarə artıq qaytarılıb!";
                return RedirectToAction(nameof(BorrowIndex));
            }

            var returnDate = DateTime.Now;

            // BorrowDate-i DB serveri, returnDate-i isə tətbiq yazır. Saatlar fərqli olsa belə qaytarılma tarixi götürülmə tarixindən əvvəl olmasın (CK_tblBorrows_ReturnDate):
            if (returnDate < borrow.BorrowDate)
            {
                returnDate = borrow.BorrowDate;
            }

            int lateDays = CalculateLateDays(borrow.BorrowDueDate, returnDate);
            decimal fineAmount = lateDays * borrow.Book.BookFineAmount;

            borrow.BorrowReturnDate = returnDate;

            // Gecikmə varsa və kitabın günlük cərimə məbləği 0-dan böyükdürsə cərimə yaradılır, avtomatik yaranmış ödənilməmiş cərimə varsa onun məbləği son hesablanmış məbləğlə əvəz olunur (hər icarəyə maksimum 1 cərimə - UQ_tblFines_BorrowID):
            bool fineSaved = false; // Uğur mesajında cərimənin yazılıb-yazılmayacağını yadda saxlayır.

            if (lateDays > 0 && fineAmount > 0)
            {
                if (borrow.TblFine == null)
                {
                    // Yeni cərimə birbaşa icarənin TblFine property-sinə verilir: EF Core BorrowId-ni özü doldurur və SaveChangesAsync() zamanı INSERT edir.
                    borrow.TblFine = new TblFine
                    {
                        FineReason = "Gecikir",
                        FineAmount = fineAmount,
                        FineIsPaid = false
                    };
                    fineSaved = true;
                }
                else if (!borrow.TblFine.FineIsPaid && borrow.TblFine.FineReason == "Gecikir")
                {
                    borrow.TblFine.FineAmount = fineAmount;
                    fineSaved = true;
                }
            }

            // İcarənin yenilənməsi və cərimə bir SaveChangesAsync() ilə yazılır: biri alınmasa, heç biri yazılmır.
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Qaytarılmanı yadda saxlamaq mümkün olmadı!";
                return RedirectToAction(nameof(BorrowIndex));
            }

            // {fineAmount:0.00} mətnin içində ədədi 2 onluq rəqəmlə göstərir.
            TempData["Success"] = fineSaved ? $"Kitab qaytarıldı! İcarənin {lateDays} gün gecikməyə görə {fineAmount:0.00} AZN cəriməsi var." : "Kitab uğurla qaytarıldı!";
            return RedirectToAction(nameof(BorrowIndex));
        }

        // GET: Admin/Borrows/BorrowDelete/5
        [HttpGet]
        public async Task<IActionResult> BorrowDelete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrow = await _context.TblBorrows.AsNoTracking().Include(b => b.User).Include(b => b.Book).Include(b => b.TblFine).FirstOrDefaultAsync(b => b.BorrowId == id);

            if (borrow == null)
            {
                return NotFound();
            }

            if (borrow.BorrowReturnDate == null)
            {
                TempData["DeleteError"] = "Bu icarəni silmək mümkün deyil! Kitab hələ qaytarılmayıb.";
                return RedirectToAction(nameof(BorrowIndex));
            }

            return View(MapToVM(borrow));
        }

        // POST: Admin/Borrows/BorrowDelete/5
        [HttpPost, ActionName("BorrowDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrowDeleteConfirmed(int id)
        {
            var borrow = await _context.TblBorrows.Include(b => b.TblFine).FirstOrDefaultAsync(b => b.BorrowId == id);

            if (borrow == null)
            {
                return NotFound();
            }

            // Kitab hələ qaytarılmayıbsa (icarə aktivdir və ya gecikirsə), icarə silinmir (itirilmiş kitabın icarəsi cərimə yazılanda bağlanır):
            // Bu yoxlama GET-də olsa da POST-da təkrar edilir, çünki POST sorğusu təsdiq səhifəsi açılmadan da göndərilə bilər.
            if (borrow.BorrowReturnDate == null)
            {
                TempData["DeleteError"] = "Bu icarəni silmək mümkün deyil! Kitab hələ qaytarılmayıb.";
                return RedirectToAction(nameof(BorrowIndex));
            }

            // Ödənilməmiş cərimə varsa, icarə silinmir:
            if (borrow.TblFine != null && !borrow.TblFine.FineIsPaid)
            {
                TempData["DeleteError"] = "Bu icarəni silmək mümkün deyil! İcarəyə bağlı ödənilməmiş cərimə mövcuddur.";
                return RedirectToAction(nameof(BorrowIndex));
            }

            // Ödənilmiş cərimə FK (NO ACTION) səbəbindən icarədən əvvəl silinir:
            if (borrow.TblFine != null)
            {
                _context.TblFines.Remove(borrow.TblFine);
            }

            _context.TblBorrows.Remove(borrow);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["DeleteError"] = "Bu icarəni silmək mümkün deyil! İcarəyə bağlı məlumatlar mövcuddur.";
                return RedirectToAction(nameof(BorrowIndex));
            }

            TempData["Success"] = "İcarə uğurla silindi!";
            return RedirectToAction(nameof(BorrowIndex));
        }
    }
}
