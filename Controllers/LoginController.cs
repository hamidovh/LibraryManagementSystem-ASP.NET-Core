/* ~/Controllers/LoginController.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Entities;
using LibraryManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagementSystem.Controllers
{
    public class LoginController : Controller
    {
        // Qeydiyyatdan keçən hər kəs yalnız istifadəçi rolunu alır (Admin rolu yalnız admin panelindən və DBdən verilə bilər):
        private const string UserRoleName = "İstifadəçi";
        private const string AdminRoleName = "Admin";

        private readonly LMSdbContext _context;
        private readonly IPasswordHasher<TblUser> _passwordHasher;

        public LoginController(LMSdbContext context, IPasswordHasher<TblUser> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // GET: Login/LoginIndex (DAXİL OL və QEYDİYYAT buttonları olan səhifə)
        [HttpGet]
        public IActionResult LoginIndex()
        {
            return View();
        }

        // GET: Login/SignIn
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        // POST: Login/SignIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(SignInVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Username və ya email ilə daxil olmaq olar:
            string login = model.Username.Trim();

            var user = await _context.TblUsers.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserUsername == login || u.UserEmail == login);

            // Username, email və ya şifrə səhv olduqda eyni mesaj göstərilir:
            if (user == null || _passwordHasher.VerifyHashedPassword(user, user.UserPasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Daxil edilən məlumatlar yanlışdır!");
                return View(model);
            }

            // İstifadəçinin məlumatları və rolu cookie-yə yazılır:
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserUsername),
                new Claim(ClaimTypes.Role, user.Role.RoleName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            // Admin admin panelinə, adi istifadəçi əsas səhifəyə yönləndirilir:
            if (user.Role.RoleName == AdminRoleName)
            {
                return RedirectToAction("MainAdminIndex", "Main", new { area = "Admin" });
            }

            return RedirectToAction("HomeIndex", "Home");
        }

        // GET: Login/SignUp
        [HttpGet]
        public IActionResult SignUp()
        {
            return View(new UserVM());
        }

        // POST: Login/SignUp
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(UserVM model)
        {
            ModelState.Remove(nameof(model.RoleId));

            if (string.IsNullOrWhiteSpace(model.UserPassword))
            {
                ModelState.AddModelError(nameof(model.UserPassword), "Şifrə daxil edilməlidir!");
            }

            var today = DateOnly.FromDateTime(DateTime.Today);

            if (model.UserDateOfBirth > today || model.UserDateOfBirth < today.AddYears(-120))
            {
                ModelState.AddModelError(nameof(model.UserDateOfBirth), "Doğum tarixini düzgün daxil edin!");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.UserName = model.UserName.Trim(); // Boşluqları yığışdırır.
            model.UserSurname = model.UserSurname.Trim();
            model.UserPersonalNo = model.UserPersonalNo.Trim().ToUpperInvariant(); // FİN böyük hərflərlə saxlanılır.
            model.UserEmail = model.UserEmail.Trim();
            model.UserPhoneNo = model.UserPhoneNo.Trim();
            model.UserAddress = model.UserAddress.Trim();
            model.UserUsername = model.UserUsername.Trim();
            model.UserSex = string.IsNullOrWhiteSpace(model.UserSex) ? null : model.UserSex.Trim();

            // 4 UNIQUE sahə:
            if (await _context.TblUsers.AnyAsync(u => u.UserPersonalNo == model.UserPersonalNo))
            {
                ModelState.AddModelError(nameof(model.UserPersonalNo), "Bu FİN kodla istifadəçi artıq mövcuddur!");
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
            var userRole = await _context.TblRoles.FirstOrDefaultAsync(r => r.RoleName == UserRoleName && r.RoleIsActive);

            if (userRole == null)
            {
                ModelState.AddModelError(string.Empty, "Qeydiyyat hazırda mümkün deyil! Zəhmət olmasa daha sonra yenidən cəhd edin.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Yeni TblUser entity-si yaradılır:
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
                RoleId = userRole!.RoleId
            };

            // Açıq şifrə DBə yazılmır, yalnız hash saxlanılır:
            user.UserPasswordHash = _passwordHasher.HashPassword(user, model.UserPassword!);

            _context.TblUsers.Add(user);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty, "Qeydiyyat mümkün olmadı! FİN kod, e-poçt, telefon nömrəsi və ya istifadəçi adı artıq istifadə edilmiş ola bilər.");
                return View(model);
            }

            TempData["Success"] = "Qeydiyyat uğurla tamamlandı! İndi hesabınıza daxil ola bilərsiniz.";
            return RedirectToAction(nameof(SignIn));
        }

        // POST: Login/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("HomeIndex", "Home");
        }

        // GET: Login/Account (istifadəçinin öz hesabı, həm admin, həm adi istifadəçi üçün)
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Account()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var user = await _context.TblUsers.AsNoTracking().Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == userId);

            // İstifadəçi DBdən silinibsə, cookie də silinir:
            if (user == null)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return RedirectToAction(nameof(SignIn));
            }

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
            var borrows = await _context.TblBorrows.AsNoTracking().Include(b => b.Book).Include(b => b.TblFine).Where(b => b.UserId == userId).OrderByDescending(b => b.BorrowDate).ToListAsync();

            model.TotalBorrowCount = borrows.Count;

            foreach (var borrow in borrows)
            {
                // Gecikmə günü = qaytarma tarixi (qaytarılmayıbsa bu gün) ilə son tarix arasındakı fərq.
                DateTime endDate = borrow.BorrowReturnDate ?? DateTime.Now;
                int lateDays = Math.Max(0, (endDate.Date - borrow.BorrowDueDate.Date).Days);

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

                if (borrow.BorrowReturnDate == null)
                {
                    model.ActiveBorrows.Add(borrowVM);
                    model.TotalPayable += borrowVM.LateAmount; // Hələ qaytarılmayan gecikmə də borca daxildir
                }
                else
                {
                    model.PastBorrows.Add(borrowVM);
                }

                if (!model.BookNames.Contains(borrow.Book.BookName))
                {
                    model.BookNames.Add(borrow.Book.BookName);
                }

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
    }
}
