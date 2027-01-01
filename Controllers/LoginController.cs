/* ~/Controllers/LoginController.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Entities;
using LibraryManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authentication; // Aşağıdakı Controller-də istifadə olunan HttpContext.SignInAsync() və SignOutAsync() metodları (hesaba giriş/çıxış əməliyyatlarını icra edən metodlar) bu using direktivindədir.
using Microsoft.AspNetCore.Authentication.Cookies; // CookieAuthenticationDefaults (tətbiqin giriş üçün cookie istifadə etdiyini bildirir) buradadır.
using Microsoft.AspNetCore.Authorization; // [Authorize] atributu buradadır.
using Microsoft.AspNetCore.Identity; // IPasswordHasher və PasswordVerificationResult: şifrənin hash-lənməsi və yoxlanması üçün.
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims; // Claim, ClaimsIdentity, ClaimsPrincipal: istifadəçi haqqında məlumatları təmsil edən class-lar.

namespace LibraryManagementSystem.Controllers
{
    // Bu controller istifadəçinin daxil olması (SignIn), qeydiyyatdan keçməsi (SignUp), çıxması (Logout), öz hesab səhifəsinə (Account) baxması və öz məlumatlarını dəyişdirməsi (AccountEdit) üçündür.
    public class LoginController : Controller
    {
        // const dəyişməyən sabitdir, dəyəri yalnız elan olunduğu yerdə verilir və onu proqram işləyərkən dəyişdirmək mümkün deyil. Rol adları kodda bir neçə yerdə istifadə olunduqları üçün səhv yazılmasın deyə bir yerdə saxlanılırlar. Qeydiyyatdan keçən hər kəs yalnız istifadəçi rolunu alır (Admin rolu yalnız admin panelindən və DB-dən verilə bilər):
        private const string UserRoleName = "İstifadəçi";
        private const string AdminRoleName = "Admin";

        private readonly LMSdbContext _context;

        // IPasswordHasher<TblUser> şifrəni hash-ə (geri çevrilə bilməyən mətnə) çevirir və daxil edilən şifrənin DB-dəki hash-ə uyğun olub-olmadığını yoxlayır. LMSdbContext kimi o da Dependency Injection ilə gəlir.
        private readonly IPasswordHasher<TblUser> _passwordHasher;

        // Burada konstruktor iki object istəyir, ikisi də Dependency Injection ilə verilir və eyni qaydada field-lərdə saxlanılırlar.
        public LoginController(LMSdbContext context, IPasswordHasher<TblUser> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // GET: Login/LoginIndex (DAXİL OL və QEYDİYYAT buttonları olan səhifə)
        [HttpGet]
        public IActionResult LoginIndex()
        {
            // View() heç bir model verilmədən çağırılanda action-ın adı ilə eyni adlı View (burada Views/Login/LoginIndex.cshtml) açılır. Bu səhifədə DB-dən göstəriləcək məlumat olmadığı üçün model lazım deyil. Burada DB-ə sorğu getmir, ona görə action async deyil və təkcə IActionResult qaytarır (Task<> yoxdur).
            return View();
        }

        // GET: Login/SignIn (boş giriş formunu göstərir)
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        // POST: Login/SignIn (giriş formundan gələn məlumatları qəbul edib istifadəçini hesabına daxil edir)
        // [HttpPost] bu action-ın yalnız HTTP POST sorğularına cavab verdiyini bildirir, yəni form method="post" ilə göndəriləndə işləyir. Eyni adlı iki SignIn metodu olduğu üçün ASP.NET Core onları HTTP metoduna görə ayırır: GET formu göstərir, POST formu qəbul edir.
        [HttpPost]
        // [ValidateAntiForgeryToken] CSRF (Cross-Site Request Forgery) hücumundan qoruyur. CSRF-də istifadəçi hesabına daxil olanda başqa bir sayt onun adından gizli şəkildə bu saytın formuna sorğu göndərə bilər. Form Tag Helper ilə yaradılanda formun içinə gizli token əlavə olunur, brauzerə isə ona uyğun ikinci token cookie kimi göndərilir. POST zamanı bu iki token bir-birinə uyğun gəlmirsə (və ya biri yoxdursa), action işləmir və HTTP 400 qaytarılır. POST sorğusu gələndə bu iki token uyğun gəlmirsə (və ya yoxdursa) action işləmir və sorğu rədd edilir (HTTP 400). Beləliklə sorğunun məhz bu saytın öz formundan gəldiyi təsdiqlənir. (Program.cs-dəki AutoValidateAntiforgeryToken filtri bütün POST sorğularında bu yoxlamanı onsuz da edir, atribut burada aydınlıq üçün saxlanılıb.)
        [ValidateAntiForgeryToken]
        // SignInVM model parametrinə formdakı input-ların dəyərləri avtomatik doldurulur (model binding: input-un name atributu ilə VM-in property adı eyni olmalıdır).
        public async Task<IActionResult> SignIn(SignInVM model)
        {
            // ModelState.IsValid model binding-dən sonra ViewModel-dəki yoxlamaların ([Required] və s.) nəticəsini göstərir. Yoxlamalardan keçməyibsə, daxil edilmiş məlumatlar itməsin və xəta mesajları göstərilsin deyə eyni View eyni model ilə yenidən göstərilir.
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Username və ya email ilə daxil olmaq olar:
            string login = model.Username.Trim();

            // Include() istifadəçinin rolunu da (TblRole) eyni sorğu ilə gətirir (SQL-də JOIN). Rolun adı aşağıda cookie-yə yazılmalı və admin olub-olmadığı yoxlanmalı olduğu üçün lazımdır. Include olmasa user.Role null olardı.
            var user = await _context.TblUsers.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserUsername == login || u.UserEmail == login);

            // Username, email və ya şifrə səhv olduqda eyni mesaj göstərilir (hansının səhv olduğunu bildirməmək üçün, çünki bu, kənar şəxsə mövcud istifadəçi adlarını tapmağa kömək edər).
            // VerifyHashedPassword() daxil edilən şifrəni DB-dəki hash ilə müqayisə edir və nəticəni PasswordVerificationResult kimi qaytarır, Failed şifrənin yanlış olduğunu bildirir. || operatorunda sol tərəf doğru olarsa (user == null) sağ tərəf yoxlanılmır, buna görə user null olanda user.UserPasswordHash oxunmur və xəta baş vermir.
            if (user == null || _passwordHasher.VerifyHashedPassword(user, user.UserPasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                // string.Empty verildikdə xəta konkret input-a deyil, formun ümumi xətası kimi əlavə olunur. SignIn.cshtml-də asp-validation-summary="ModelOnly" ilə göstərilir.
                ModelState.AddModelError(string.Empty, "Daxil edilən məlumatlar yanlışdır!");
                return View(model);
            }

            // İstifadəçinin məlumatları və rolu cookie-yə yazılır (cookie-nin yaradılması aşağıdakı SignInUser metodundadır):
            await SignInUser(user);

            // Admin admin panelinə, adi istifadəçi əsas səhifəyə yönləndirilir:
            // RedirectToAction() brauzerə başqa action-a yeni sorğu göndərməyi əmr edir (HTTP 302). View(model)-dan fərqi budur ki, bu zaman səhifə yenilənəndə form təkrar göndərilmir. area = "Admin" Admin area-sındakı Main controller-inə keçidi göstərir.
            if (user.Role.RoleName == AdminRoleName)
            {
                return RedirectToAction("MainAdminIndex", "Main", new { area = "Admin" });
            }

            return RedirectToAction("HomeIndex", "Home");
        }

        // GET: Login/SignUp (boş qeydiyyat formunu göstərir)
        [HttpGet]
        public IActionResult SignUp()
        {
            // Boş UserVM göndərilir ki, SignUp.cshtml-də Model null olmasın və form input-ları (asp-for) bu modelə bağlana bilsin.
            return View(new UserVM());
        }

        // POST: Login/SignUp (qeydiyyat formundan gələn məlumatları yoxlayıb yeni istifadəçini DB-ə yazır)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(UserVM model)
        {
            // UserVM-də RoleId üçün [Range(1, int.MaxValue)] yoxlaması var, amma qeydiyyat formunda rol seçimi yoxdur və RoleId 0 gəlir. Formu düzgün doldurmuş istifadəçi əsassız xəta görməsin deyə RoleId-nin yoxlama nəticəsi ModelState-dən silinir (rol aşağıda DB-dən təyin olunur).
            // nameof(model.RoleId) "RoleId" mətnini qaytarır. Mətni əl ilə yazmaq əvəzinə nameof() istifadə olunur ki, property adı dəyişdirilsə compiler xəta göstərib səhvi dərhal bildirsin.
            ModelState.Remove(nameof(model.RoleId));

            // UserPassword-də [Required] yoxdur (Edit-də boş qala bilir), buna görə qeydiyyatda şifrənin daxil edilməsi burada əl ilə yoxlanılır. AddModelError(sahənin adı, mesaj) xətanı həmin sahənin yanında göstərir (asp-validation-for).
            if (string.IsNullOrWhiteSpace(model.UserPassword))
            {
                ModelState.AddModelError(nameof(model.UserPassword), "Şifrə daxil edilməlidir!");
            }

            // Doğum tarixi gələcəkdə və ya 150 ildən əvvəl ola bilməz:
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (model.UserDateOfBirth > today || model.UserDateOfBirth < today.AddYears(-150))
            {
                ModelState.AddModelError(nameof(model.UserDateOfBirth), "Doğum tarixini düzgün daxil edin!");
            }

            // Yuxarıdakı əl ilə əlavə edilmiş xətalar da daxil olmaqla ən azı bir xəta varsa, form xətalarla birlikdə yenidən göstərilir:
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.UserName = model.UserName.Trim(); // Boşluqlar yığışdırılır.
            model.UserSurname = model.UserSurname.Trim();
            model.UserPersonalNo = model.UserPersonalNo.Trim().ToUpperInvariant(); // // FİN-də yalnız böyük hərf və rəqəm qəbul olunur (UserVM-dəki yoxlama). ToUpperInvariant() kompüterin dil ayarından asılı olmadan eyni nəticə verir.
            model.UserEmail = model.UserEmail.Trim();
            model.UserPhoneNo = model.UserPhoneNo.Trim();
            model.UserAddress = model.UserAddress.Trim();
            model.UserUsername = model.UserUsername.Trim();
            model.UserSex = string.IsNullOrWhiteSpace(model.UserSex) ? null : model.UserSex.Trim(); // Cins seçilməyibsə (boşdursa) DB-ə boş mətn yox, null yazılır.

            // 4 UNIQUE sahə:
            // DB-də bu sahələr UNIQUE olduğu üçün var olan dəyər təkrar yazılsa DB xəta verərdi. Əvvəlcədən yoxlanılır ki, istifadəçiyə hansı sahənin təkrar olduğu aydın mesajla göstərilsin. AnyAsync() şərti ödəyən qeyd varsa true qaytarır.
            if (await _context.TblUsers.AnyAsync(u => u.UserPersonalNo == model.UserPersonalNo))
            {
                ModelState.AddModelError(nameof(model.UserPersonalNo), "Bu FİN ilə istifadəçi artıq mövcuddur!");
            }

            if (await _context.TblUsers.AnyAsync(u => u.UserEmail == model.UserEmail))
            {
                ModelState.AddModelError(nameof(model.UserEmail), "Bu e-poçt ünvanı ilə istifadəçi artıq mövcuddur!");
            }

            if (await _context.TblUsers.AnyAsync(u => u.UserPhoneNo == model.UserPhoneNo))
            {
                ModelState.AddModelError(nameof(model.UserPhoneNo), "Bu telefon nömrəsi ilə istifadəçi artıq mövcuddur!");
            }

            if (await _context.TblUsers.AnyAsync(u => u.UserUsername == model.UserUsername))
            {
                ModelState.AddModelError(nameof(model.UserUsername), "Bu istifadəçi adı artıq istifadə olunur!");
            }

            // Qeydiyyatdan keçən istifadəçiyə həmişə adi istifadəçi rolu verilir:
            // Rol formdan yox, DB-dən adına görə tapılır. Beləliklə istifadəçi formu dəyişdirib özünə Admin rolu verə bilməz.
            var userRole = await _context.TblRoles.FirstOrDefaultAsync(r => r.RoleName == UserRoleName);

            // DB-də "İstifadəçi" rolu yoxdursa qeydiyyat mümkün olmur (sahəyə aid olmayan ümumi xəta):
            if (userRole == null)
            {
                ModelState.AddModelError(string.Empty, "Qeydiyyat hazırda mümkün deyil! Zəhmət olmasa daha sonra yenidən cəhd edin.");
            }

            // Təkrar sahə və ya rol xətası aşkar olunubsa, DB-ə yazılmadan form yenidən göstərilir:
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Yeni TblUser entity-si yaradılır:
            // Formdan gələn məlumatlar ViewModel-dədir (UserVM), DB-ə isə entity (TblUser) yazılır, buna görə dəyərlər VM-dən entity-yə köçürülür.
            var user = new TblUser
            {
                UserName = model.UserName,
                UserSurname = model.UserSurname,
                UserDateOfBirth = model.UserDateOfBirth,
                UserSex = model.UserSex,
                UserPersonalNo = model.UserPersonalNo,
                UserEmail = model.UserEmail,
                UserPhoneNo = model.UserPhoneNo,
                UserAddress = model.UserAddress,
                UserUsername = model.UserUsername,
                UserIsActive = true,
                RoleId = userRole!.RoleId // ! işarəsi compiler-ə userRole-un burada null olmadığını bildirir (null olsa idi yuxarıdakı yoxlamada action artıq dayanmış olardı).
            };

            // Açıq şifrə DB-ə yazılmır, yalnız hash saxlanılır:
            // HashPassword() şifrəni hash-ə çevirir. Hash-i birbaşa geri çevirmək olmur, ona görə DB-də açıq şifrə saxlanılmır. model.UserPassword-dəki ! işarəsi yuxarıda şifrənin boş olmadığı yoxlanıldığı üçün null olmayacağını bildirir.
            user.UserPasswordHash = _passwordHasher.HashPassword(user, model.UserPassword!);

            // Add() yeni istifadəçini yalnız EF Core-a bildirir, hələ DB-ə yazmır. DB-ə yazılma SaveChangesAsync() ilə olur (INSERT sorğusu göndərilir).
            _context.TblUsers.Add(user);

            // try-catch DB-ə yazılarkən baş verə biləcək xətanı tutur. DbUpdateException DB-ə yazma uğursuz olanda atılır. Məsələn eyni anda başqa istifadəçi eyni istifadəçi adı ilə qeydiyyatdan keçərsə, yuxarıdakı yoxlamalar keçilsə də DB UNIQUE qaydasına görə yazmanı rədd edir.
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Qeydiyyat mümkün olmadı!");
                return View(model);
            }

            // TempData məlumatı növbəti sorğuya daşıyır və oxunandan sonra silinir. RedirectToAction yeni sorğu başladır, ViewBag isə yalnız cari sorğuda yaşadığı üçün bu mesaj onunla itərdi. Mesaj TempData sayəsində SignIn.cshtml-də göstərilir.
            TempData["Success"] = "Qeydiyyat uğurla tamamlandı! İndi hesabınıza daxil ola bilərsiniz.";

            // nameof(SignIn) "SignIn" mətnini verir, yəni istifadəçi giriş səhifəsinə (GET SignIn) yönləndirilir.
            return RedirectToAction(nameof(SignIn));
        }

        // POST: Login/Logout (istifadəçini sistemdən çıxarır)
        // Çıxış məlumatı dəyişdirən əməliyyat olduğu üçün GET yox, POST ilə edilir. GET linkinə kənar saytlar istifadəçini xəbərsiz çıxara bilər, POST + [ValidateAntiForgeryToken] isə yalnız saytın öz formundan gələn sorğunu qəbul edir (Account.cshtml-dəki logoutForm).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // SignOutAsync() giriş cookie-sini silir, bundan sonra istifadəçi daxil olmamış sayılır.
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("HomeIndex", "Home");
        }

        // GET: Login/Account (istifadəçinin öz hesabı, həm admin, həm adi istifadəçi üçün)
        // [Authorize] bu action-a yalnız daxil olmuş istifadəçilərin girə bilməsini təmin edir. Daxil olmayan istifadəçi Program.cs-də təyin olunmuş giriş səhifəsinə yönləndirilir.
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Account()
        {
            // User cari sorğunu göndərən istifadəçidir, cookie-dən bərpa olunur. FindFirstValue(ClaimTypes.NameIdentifier) SignIn zamanı cookie-yə yazılmış istifadəçi ID-sini mətn kimi qaytarır, int.Parse() onu int-ə çevirir. ! işarəsi [Authorize] sayəsində bu claim-in mövcud olacağını (null olmayacağını) bildirir.
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Giriş edən istifadəçi DB-dən tapılır (məlumat yalnız göstəriləcək, dəyişdirilməyəcək, ona görə də AsNoTracking). Rolun adı lazım olduğu üçün Include() ilə rol da gətirilir.
            var user = await _context.TblUsers.AsNoTracking().Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);

            // İstifadəçi DB-dən silinibsə, cookie də silinir:
            // Cookie hələ qüvvədədir, amma həmin istifadəçi məlumatı artıq DB-də yoxdur. Belə olan halda cookie silinir və istifadəçi giriş səhifəsinə yönləndirilir.
            if (user == null)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction(nameof(SignIn));
            }

            // AccountVM bütün hesab səhifəsinin məlumatlarını (istifadəçi, icarələr, cərimələr) bir yerdə saxlayan ViewModel-dir. Aşağıda addım-addım doldurulur.
            var model = new AccountVM();

            // UserPasswordHash VM-ə köçürülmür:
            model.User = new UserVM
            {
                UserId = user.UserId,
                UserName = user.UserName,
                UserSurname = user.UserSurname,
                UserDateOfBirth = user.UserDateOfBirth,
                UserSex = user.UserSex,
                UserPersonalNo = user.UserPersonalNo,
                UserEmail = user.UserEmail,
                UserPhoneNo = user.UserPhoneNo,
                UserAddress = user.UserAddress,
                UserUsername = user.UserUsername,
                UserRegistrationDate = user.UserRegistrationDate,
                RoleName = user.Role.RoleName
            };

            // İstifadəçinin bütün icarələri kitab və cərimə ilə birlikdə gətirilir:
            // Include() ilə icarənin kitabı və varsa cəriməsi də gətirilir. Where yalnız bu istifadəçinin icarələrini saxlayır, OrderByDescending ən yeni icarələri yuxarıda göstərir.
            var borrows = await _context.TblBorrows.AsNoTracking().Include(b => b.Book).Include(b => b.TblFine).Where(b => b.UserId == userId).OrderByDescending(b => b.BorrowDate).ToListAsync();

            model.TotalBorrowCount = borrows.Count;

            // foreach hər icarəni ayrı-ayrılıqda yoxlayır: gecikmə günlərini hesablayır, icarəni aktiv/keçmiş siyahısına, cəriməni ödənilmiş/ödənilməmiş siyahısına əlavə edir və borcu ümumi məbləğə əlavə edir.
            foreach (var borrow in borrows)
            {
                // Gecikdiyi günlərin sayı = kitabın fiziki olaraq qaytarıldığı tarix (qaytarılmayıbsa bu gün) ilə qaytarılmalı olduğu son tarix arasındakı fərq.
                // ?? operatoru sol tərəf null-dırsa sağ tərəfi verir: kitab qaytarılıbsa qaytarma tarixi, qaytarılmayıbsa indiki vaxt götürülür.
                DateTime endDate = borrow.BorrowReturnDate ?? DateTime.Now;

                // .Date saat hissəsini atır, yalnız günlər müqayisə olunur. İki tarixin fərqi (TimeSpan) .Days ilə gün sayına çevrilir. Math.Max(0, ...) kitab vaxtından əvvəl və ya vaxtında qaytarılanda fərq mənfi çıxmasın və gecikmə günlərinin sayı 0 olsun deyə istifadə olunur.
                int lateDays = Math.Max(0, (endDate.Date - borrow.BorrowDueDate.Date).Days);

                // Bu icarə üçün cədvəl sətrinin məlumatı hazırlanır.
                // LateAmount bu bir icarənin gecikmə borcudur: gecikən günlərin sayı * kitabın günlük cərimə məbləği. Məsələn günlük cərimə 0.50 AZN, gecikmə 10 gündürsə, LateAmount 5.00 AZN olur. Hər icarənin öz LateAmount dəyəri var.
                var borrowVM = new AccountBorrowVM
                {
                    BookName = borrow.Book.BookName,
                    BorrowDate = borrow.BorrowDate,
                    BorrowDueDate = borrow.BorrowDueDate,
                    BorrowReturnDate = borrow.BorrowReturnDate,
                    FinePerDay = borrow.Book.BookFineAmount,
                    LateDays = lateDays,
                    LateAmount = lateDays * borrow.Book.BookFineAmount
                };

                // Qaytarma tarixi yoxdursa kitab hələ qaytarılmayıb (aktiv icarə), varsa keçmiş icarədir:
                if (borrow.BorrowReturnDate == null)
                {
                    model.ActiveBorrows.Add(borrowVM);

                    // TotalPayable istifadəçinin bütün borclarının cəmidir (səhifədə "Ödənilməli ümumi cərimə məbləği" kimi göstərilir). Dövr başlayanda 0-dır, hər borc tapılanda ona əlavə olunur (a += b yazılışı a = a + b deməkdir).
                    // Beləliklə fərq belədir: LateAmount tək bir icarənin borcudur, TotalPayable isə bütün icarələrin və cərimələrin borclarının cəmidir.
                    // Qaytarılmayan kitabın gecikmə borcu hələ bağlanmayıb və hər gün artır. Gecikmə cəriməsi artıq yaranıbsa (OverdueFineService), borc aşağıda cərimənin özü ilə hesablanır və iki dəfə sayılmasın deyə LateAmount yalnız cərimə hələ yoxdursa əlavə olunur. Qaytarılmış icarələrin LateAmount-u əlavə olunmur, onların cəriməsi (varsa) aşağıda TblFine üzərindən hesablanır.
                    if (borrow.TblFine == null)
                    {
                        model.TotalPayable += borrowVM.LateAmount;
                    }
                }
                else
                {
                    model.PastBorrows.Add(borrowVM);
                }

                // "Götürdüyüm kitablar" siyahısında hər kitab yalnız bir dəfə görünməlidir, amma istifadəçi eyni kitabı bir neçə dəfə götürə bilər. Ona görə əvvəlcə yoxlanılır: Contains() siyahıda bu kitab adı artıq varsa true qaytarır, ! işarəsi isə "yoxdursa" deməkdir. Yəni ad siyahıda YOXDURSA Add() ilə əlavə olunur, varsa heç nə edilmir.
                if (!model.BookNames.Contains(borrow.Book.BookName))
                {
                    model.BookNames.Add(borrow.Book.BookName);
                }

                // Hər icarənin cəriməsi olmaya bilər (TblFine null olur), cərimə varsa onun məlumatı hazırlanır:
                if (borrow.TblFine != null)
                {
                    var fineVM = new AccountFineVM
                    {
                        BookName = borrow.Book.BookName,
                        FineReason = borrow.TblFine.FineReason,
                        FineDate = borrow.TblFine.FineDate,
                        FinePerDay = borrow.Book.BookFineAmount,
                        LateDays = lateDays,
                        FineAmount = borrow.TblFine.FineAmount,
                        FinePaymentDate = borrow.TblFine.FinePaymentDate
                    };

                    // Ödənilmiş cərimə keçmiş cərimələrə düşür. Ödənilməmiş cərimə aktiv cərimələrə düşür və hələ ödənilməli olduğu üçün ümumi borca (TotalPayable) əlavə olunur:
                    if (borrow.TblFine.FineIsPaid)
                    {
                        model.PaidFines.Add(fineVM);
                    }
                    else
                    {
                        model.UnpaidFines.Add(fineVM);
                        model.TotalPayable += fineVM.FineAmount;
                    }
                }
            }

            return View(model);
        }

        // GET: Login/AccountEdit (istifadəçinin öz məlumatlarını dəyişdirmə formu)
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> AccountEdit()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.TblUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == userId);

            // İstifadəçi DB-dən silinibsə, cookie də silinir:
            if (user == null)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction(nameof(SignIn));
            }

            // UserPasswordHash VM-ə köçürülmür, şifrə sahələri boş qalır:
            var model = new AccountEditVM
            {
                UserName = user.UserName,
                UserSurname = user.UserSurname,
                UserDateOfBirth = user.UserDateOfBirth,
                UserSex = user.UserSex,
                UserPersonalNo = user.UserPersonalNo,
                UserEmail = user.UserEmail,
                UserPhoneNo = user.UserPhoneNo,
                UserAddress = user.UserAddress,
                UserUsername = user.UserUsername
            };

            return View(model);
        }

        // POST: Login/AccountEdit (formdan gələn məlumatları yoxlayıb istifadəçinin öz qeydini yeniləyir)
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AccountEdit(AccountEditVM model)
        {
            // İstifadəçi ID-si formdan yox, cookie-dən götürülür ki, başqasının məlumatını dəyişmək mümkün olmasın:
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.TblUsers.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction(nameof(SignIn));
            }

            // Doğum tarixi gələcəkdə və ya 150 ildən əvvəl ola bilməz:
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (model.UserDateOfBirth > today || model.UserDateOfBirth < today.AddYears(-150))
            {
                ModelState.AddModelError(nameof(model.UserDateOfBirth), "Doğum tarixini düzgün daxil edin!");
            }

            // Yeni şifrə yazılıbsa cari şifrə də düzgün daxil edilməlidir:
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                if (string.IsNullOrWhiteSpace(model.CurrentPassword) || _passwordHasher.VerifyHashedPassword(user, user.UserPasswordHash, model.CurrentPassword) == PasswordVerificationResult.Failed)
                {
                    ModelState.AddModelError(nameof(model.CurrentPassword), "Cari şifrə yanlışdır!");
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.UserName = model.UserName.Trim();
            model.UserSurname = model.UserSurname.Trim();
            model.UserPersonalNo = model.UserPersonalNo.Trim().ToUpperInvariant();
            model.UserEmail = model.UserEmail.Trim();
            model.UserPhoneNo = model.UserPhoneNo.Trim();
            model.UserAddress = model.UserAddress.Trim();
            model.UserUsername = model.UserUsername.Trim();
            model.UserSex = string.IsNullOrWhiteSpace(model.UserSex) ? null : model.UserSex.Trim();

            // Heç bir dəyişiklik edilməyibsə DB-ə heç nə yazılmır və xəbərdarlıq mesajı göstərilir. Şifrə sahəsi boşdursa şifrə dəyişdirilmir:
            bool isNotChanged = user.UserName == model.UserName && user.UserSurname == model.UserSurname && user.UserDateOfBirth == model.UserDateOfBirth && user.UserSex == model.UserSex && user.UserPersonalNo == model.UserPersonalNo && user.UserEmail == model.UserEmail && user.UserPhoneNo == model.UserPhoneNo && user.UserAddress == model.UserAddress && user.UserUsername == model.UserUsername && string.IsNullOrWhiteSpace(model.NewPassword);

            if (isNotChanged)
            {
                ModelState.AddModelError(string.Empty, "Heç bir dəyişiklik edilməyib!");
                return View(model);
            }

            // 4 UNIQUE sahə başqa istifadəçiyə aid olmamalıdır (istifadəçinin öz qeydi yoxlamadan çıxarılır):
            if (await _context.TblUsers.AnyAsync(u => u.UserPersonalNo == model.UserPersonalNo && u.UserId != userId))
            {
                ModelState.AddModelError(nameof(model.UserPersonalNo), "Bu FİN başqa istifadəçiyə aiddir!");
            }

            if (await _context.TblUsers.AnyAsync(u => u.UserEmail == model.UserEmail && u.UserId != userId))
            {
                ModelState.AddModelError(nameof(model.UserEmail), "Bu e-poçt ünvanı başqa istifadəçiyə aiddir!");
            }

            if (await _context.TblUsers.AnyAsync(u => u.UserPhoneNo == model.UserPhoneNo && u.UserId != userId))
            {
                ModelState.AddModelError(nameof(model.UserPhoneNo), "Bu telefon nömrəsi başqa istifadəçiyə aiddir!");
            }

            if (await _context.TblUsers.AnyAsync(u => u.UserUsername == model.UserUsername && u.UserId != userId))
            {
                ModelState.AddModelError(nameof(model.UserUsername), "Bu istifadəçi adı artıq istifadə olunur!");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            user.UserName = model.UserName;
            user.UserSurname = model.UserSurname;
            user.UserDateOfBirth = model.UserDateOfBirth;
            user.UserSex = model.UserSex;
            user.UserPersonalNo = model.UserPersonalNo;
            user.UserEmail = model.UserEmail;
            user.UserPhoneNo = model.UserPhoneNo;
            user.UserAddress = model.UserAddress;
            user.UserUsername = model.UserUsername;
            user.UserUpdatedDate = DateTime.Now;

            // Şifrə yalnız yeni şifrə yazılıbsa dəyişir:
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                user.UserPasswordHash = _passwordHasher.HashPassword(user, model.NewPassword);
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Məlumatları yadda saxlamaq mümkün olmadı!");
                return View(model);
            }

            // İstifadəçi adı dəyişmiş ola bilər, ona görə cookie yenilənir:
            await SignInUser(user);

            TempData["Success"] = "Məlumatlarınız uğurla yeniləndi!";
            return RedirectToAction(nameof(Account));
        }

        // Giriş cookie-sini yaradır. SignIn-də və AccountEdit-də istifadə olunur (ad və ya istifadəçi adı dəyişəndə cookie-dəki məlumat köhnə qalmasın). user.Role Include ilə gətirilmiş olmalıdır.
        private async Task SignInUser(TblUser user)
        {
            // Claim istifadəçi haqqında bir məlumat parçasıdır (tip + dəyər). NameIdentifier istifadəçinin ID-sidir (Account action-ında istifadə olunur), Name istifadəçi adıdır (_Layout-da göstərilir), Role rolun adıdır ([Authorize] və User.IsInRole("Admin") bunu yoxlayır).
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserUsername),
                new Claim(ClaimTypes.Role, user.Role.RoleName)
            };

            // ClaimsIdentity claim-ləri bir yerə yığır və hansı authentication üsulundan (cookie) istifadə olunduğunu bildirir. ClaimsPrincipal isə istifadəçinin özünü təmsil edir və identity-ni saxlayır.
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // SignInAsync() ClaimsPrincipal-ı şifrələnmiş cookie şəklində brauzerə göndərir. Brauzer bu cookie-ni hər sonrakı sorğu ilə geri qaytarır, ASP.NET Core da bu cookie-yə əsasən istifadəçini (User property-sini) bərpa edir. Eyni scheme ilə yenidən çağırılanda köhnə cookie yenisi ilə əvəz olunur.
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        }
    }
}
