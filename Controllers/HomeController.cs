/* ~/Controllers/HomeController.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Entities;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly LMSdbContext _context;

        public HomeController(LMSdbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> HomeIndex(int? categoryId, int? authorId, int page = 1, string? search = null)
        {
            // Bir səhifədə göstəriləcək maksimum kitab sayı:
            int pageSize = 21;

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

            // Sidebara gələcək müəlliflər:
            ViewBag.Authors = await _context.TblAuthors.AsNoTracking().OrderBy(a => a.AuthorName).ThenBy(a => a.AuthorSurname).Select(a => new AuthorVM
            {
                AuthorId = a.AuthorId,
                AuthorName = a.AuthorName,
                AuthorSurname = a.AuthorSurname
            }).ToListAsync();

            var books = _context.TblBooks.AsNoTracking();

            search = search?.Trim();
            if (!string.IsNullOrWhiteSpace(search))
            {
                books = books.Where(b => b.BookName.Contains(search) || b.BookIsbn.Contains(search));
            }

            // Bir kateqoriya seçilibsə yalnız həmin kateqoriyaya aid kitablar qalır:
            if (categoryId.HasValue)
            {
                books = books.Where(b => b.Categories.Any(c => c.CategoryId == categoryId.Value));
            }

            // Bir müəllif seçilibsə yalnız həmin müəllifə aid kitablar qalır:
            if (authorId.HasValue)
            {
                books = books.Where(b => b.Authors.Any(a => a.AuthorId == authorId.Value));
            }

            // Kitabların ümumi sayı və ümumi səhifə sayı:
            int totalBooks = await books.CountAsync();
            int totalPages = (int)Math.Ceiling(totalBooks / (double)pageSize);

            // Mövcud olmayan sonrakı səhifəyə keçidin qarşısı alınır:
            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            // Yalnız cari səhifəyə aid kitablar ViewModelə çevrilir:
            var bookList = await books.OrderByDescending(b => b.BookCreatedDate).ThenBy(b => b.BookId).Skip((page - 1) * pageSize).Take(pageSize).Select(b => new BookVM
            {
                BookId = b.BookId,
                BookName = b.BookName,
                BookIsbn = b.BookIsbn,
                BookFineAmount = b.BookFineAmount,
                Authors = b.Authors.ToList(),
                CurrentImagePath = b.TblBookImages.OrderBy(i => i.ImageSortOrder).Select(i => i.ImagePath).FirstOrDefault()
            }).ToListAsync();

            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SelectedAuthorId = authorId;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(bookList);
        }

        // GET: Home/BookDetails/5
        [HttpGet]
        public async Task<IActionResult> BookDetails(int id)
        {
            var book = await _context.TblBooks.AsNoTracking().Include(b => b.TblBookImages).Include(b => b.Authors).Include(b => b.Categories).FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null)
            {
                return NotFound();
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

            // Stokda kitab var və ümumi stok miqdarı hazırda icarədə olan kitablardən çoxdur:
            int activeBorrows = await _context.TblBorrows.CountAsync(b => b.BookId == id && b.BorrowReturnDate == null);
            ViewBag.InStock = book.BookStockQuantity > activeBorrows;

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
