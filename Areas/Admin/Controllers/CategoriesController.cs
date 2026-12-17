/* ~/Areas/Admin/Controllers/CategoriesController.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Entities;
using LibraryManagementSystem.Models.ViewModels;
using LibraryManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace LibraryManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly LMSdbContext _context;
        private readonly IImageStore _images;

        public CategoriesController(LMSdbContext context, IImageStore images)
        {
            _context = context;
            _images = images;
        }

        // GET: Admin/Categories/CategoryIndex
        [HttpGet]
        public async Task<IActionResult> CategoryIndex(string sortOrder = "date_desc", int page = 1, string? search = null)
        {
            int pageSize = 20;

            if (page < 1)
            {
                page = 1;
            }

            var categories = _context.TblCategories.AsNoTracking().Include(c => c.TblCategoryImages).AsQueryable();

            search = search?.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                categories = categories.Where(c => c.CategoryName.Contains(search));
            }

            switch (sortOrder)
            {
                case "name_asc":
                    categories = categories.OrderBy(c => c.CategoryName).ThenBy(c => c.CategoryId);
                    break;
                case "name_desc":
                    categories = categories.OrderByDescending(c => c.CategoryName).ThenByDescending(c => c.CategoryId);
                    break;
                case "date_asc":
                    categories = categories.OrderBy(c => c.CategoryCreatedDate).ThenBy(c => c.CategoryId);
                    break;
                default:
                    categories = categories.OrderByDescending(c => c.CategoryCreatedDate).ThenByDescending(c => c.CategoryId);
                    sortOrder = "date_desc";
                    break;
            }

            int totalCategories = await categories.CountAsync();

            int totalPages = (int)Math.Ceiling(totalCategories / (double)pageSize);

            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            var categoryList = await categories.Skip((page - 1) * pageSize).Take(pageSize).Select(c => new CategoryVM
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                CategoryDescription = c.CategoryDescription,
                CategoryIsActive = c.CategoryIsActive,
                CategoryCreatedDate = c.CategoryCreatedDate,
                CategoryUpdatedDate = c.CategoryUpdatedDate,
                TblCategoryImages = c.TblCategoryImages.OrderBy(i => i.ImageSortOrder).ToList()
            }).ToListAsync();

            ViewBag.SortOrder = sortOrder;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.Search = search;

            return View(categoryList);
        }

        // GET: Admin/Categories/CategoryCreate
        [HttpGet]
        public IActionResult CategoryCreate()
        {
            var model = new CategoryVM
            {
                CategoryIsActive = true
            };

            return View(model);
        }

        // POST: Admin/Categories/CategoryCreate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CategoryCreate(CategoryVM model)
        {
            string? imageError = _images.Validate(model.ImageFile);
            if (imageError != null)
            {
                ModelState.AddModelError(nameof(model.ImageFile), imageError);
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.CategoryName = model.CategoryName.Trim();
            model.CategoryDescription = string.IsNullOrWhiteSpace(model.CategoryDescription) ? null : model.CategoryDescription.Trim();

            bool categoryExists = await _context.TblCategories.AnyAsync(c => c.CategoryName == model.CategoryName);
            if (categoryExists)
            {
                ModelState.AddModelError(nameof(model.CategoryName), "Bu adda kateqoriya artıq mövcuddur!");
                return View(model);
            }

            var category = new TblCategory
            {
                CategoryName = model.CategoryName,
                CategoryDescription = model.CategoryDescription,
                CategoryIsActive = model.CategoryIsActive
            };

            string? newFileName = null;
            if (model.ImageFile is { Length: > 0 })
            {
                newFileName = await _images.SaveAsync(model.ImageFile);
                category.TblCategoryImages.Add(new TblCategoryImage { ImagePath = newFileName, ImageSortOrder = 0 });
            }

            _context.TblCategories.Add(category);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                _images.Delete(newFileName);
                ModelState.AddModelError(string.Empty, "Kateqoriyanı əlavə etmək mümkün olmadı! Eyni adlı kateqoriya artıq mövcud ola bilər.");
                return View(model);
            }

            TempData["Success"] = "Kateqoriya uğurla əlavə edildi!";
            return RedirectToAction(nameof(CategoryIndex));
        }

        // GET: Admin/Categories/CategoryEdit/5
        [HttpGet]
        public async Task<IActionResult> CategoryEdit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.TblCategories.AsNoTracking().Include(c => c.TblCategoryImages).FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryVM
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription,
                CategoryIsActive = category.CategoryIsActive,
                CategoryCreatedDate = category.CategoryCreatedDate,
                CategoryUpdatedDate = category.CategoryUpdatedDate,
                TblCategoryImages = category.TblCategoryImages.OrderBy(i => i.ImageSortOrder).ToList()
            };

            return View(model);
        }

        private bool CategoryExists(int id)
        {
            return _context.TblCategories.Any(c => c.CategoryId == id);
        }

        // POST: Admin/Categories/CategoryEdit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CategoryEdit(int id, CategoryVM model)
        {
            if (id != model.CategoryId)
            {
                return NotFound();
            }

            var category = await _context.TblCategories.Include(c => c.TblCategoryImages).FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            void Refill()
            {
                model.CategoryCreatedDate = category.CategoryCreatedDate;
                model.CategoryUpdatedDate = category.CategoryUpdatedDate;
                model.TblCategoryImages = category.TblCategoryImages.OrderBy(i => i.ImageSortOrder).ToList();
            }

            string? imageError = _images.Validate(model.ImageFile);

            if (imageError != null)
            {
                ModelState.AddModelError(nameof(model.ImageFile), imageError);
            }

            if (!ModelState.IsValid)
            {
                Refill();

                return View(model);
            }

            model.CategoryName = model.CategoryName.Trim();
            model.CategoryDescription = string.IsNullOrWhiteSpace(model.CategoryDescription) ? null : model.CategoryDescription.Trim();

            bool noImageChange = (model.ImageFile is null || model.ImageFile.Length == 0) && !model.DeleteImage;

            bool isNotChanged = string.Equals(category.CategoryName, model.CategoryName, StringComparison.Ordinal) && string.Equals(category.CategoryDescription ?? string.Empty, model.CategoryDescription ?? string.Empty, StringComparison.Ordinal) && category.CategoryIsActive == model.CategoryIsActive && noImageChange;

            if (isNotChanged)
            {
                Refill();

                ModelState.AddModelError(string.Empty, "Heç bir dəyişiklik edilməyib!");
                return View(model);
            }

            bool categoryExists = await _context.TblCategories.AnyAsync(c => c.CategoryName == model.CategoryName && c.CategoryId != id);
            if (categoryExists)
            {
                Refill();

                ModelState.AddModelError(nameof(model.CategoryName), "Bu adda başqa kateqoriya artıq mövcuddur!");
                return View(model);
            }

            category.CategoryName = model.CategoryName;
            category.CategoryDescription = model.CategoryDescription;
            category.CategoryIsActive = model.CategoryIsActive;
            category.CategoryUpdatedDate = DateTime.Now;

            var oldImage = category.TblCategoryImages.OrderBy(i => i.ImageSortOrder).FirstOrDefault();
            var filesToDelete = new List<string>();
            string? newFileName = null;

            if (model.DeleteImage && oldImage != null)
            {
                filesToDelete.Add(oldImage.ImagePath);
                _context.TblCategoryImages.Remove(oldImage);
                oldImage = null;
            }

            if (model.ImageFile is { Length: > 0 })
            {
                newFileName = await _images.SaveAsync(model.ImageFile);
                if (oldImage != null)
                {
                    filesToDelete.Add(oldImage.ImagePath);
                    oldImage.ImagePath = newFileName;
                    oldImage.ImageSortOrder = 0;
                }
                else
                {
                    category.TblCategoryImages.Add(new TblCategoryImage { ImagePath = newFileName, ImageSortOrder = 0 });
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                _images.Delete(newFileName);

                if (!CategoryExists(id))
                {
                    TempData["Error"] = "Bu kateqoriya artıq mövcud deyil (silinib)!";
                    return RedirectToAction(nameof(CategoryIndex));
                }
                throw;
            }
            catch (DbUpdateException)
            {
                _images.Delete(newFileName);

                TempData["Error"] = "Dəyişiklikləri yadda saxlamaq mümkün olmadı! Eyni adlı kateqoriya yaranmış ola bilər, zəhmət olmasa yenidən cəhd edin.";
                return RedirectToAction(nameof(CategoryEdit), new { id });
            }

            foreach (var fileName in filesToDelete)
            {
                _images.Delete(fileName);
            }

            TempData["Success"] = "Dəyişikliklər uğurla yadda saxlanıldı!";
            return RedirectToAction(nameof(CategoryIndex));
        }

        // GET: Admin/Categories/CategoryDelete/5
        [HttpGet]
        public async Task<IActionResult> CategoryDelete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.TblCategories.AsNoTracking().Include(c => c.TblCategoryImages).FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            var model = new CategoryVM
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CategoryDescription = category.CategoryDescription,
                CategoryIsActive = category.CategoryIsActive,
                CategoryCreatedDate = category.CategoryCreatedDate,
                CategoryUpdatedDate = category.CategoryUpdatedDate,
                TblCategoryImages = category.TblCategoryImages.OrderBy(i => i.ImageSortOrder).ToList()
            };

            return View(model);
        }

        // POST: Admin/Categories/CategoryDelete/5
        [HttpPost, ActionName("CategoryDelete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CategoryDeleteConfirmed(int id)
        {
            var category = await _context.TblCategories.Include(c => c.TblCategoryImages).FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            bool hasBooks = await _context.TblBooks.AnyAsync(b => b.Categories.Any(c => c.CategoryId == id));

            if (hasBooks)
            {
                TempData["DeleteError"] = "Bu kateqoriyanı silmək mümkün deyil! Kateqoriyaya bağlı kitablar mövcuddur.";
                return RedirectToAction(nameof(CategoryIndex));
            }

            var imagePaths = category.TblCategoryImages.Select(i => i.ImagePath).ToList();

            _context.TblCategories.Remove(category);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["DeleteError"] = "Bu kateqoriyanı silmək mümkün deyil! Kateqoriyaya bağlı məlumatlar mövcuddur.";
                return RedirectToAction(nameof(CategoryIndex));
            }

            foreach (var imagePath in imagePaths)
            {
                _images.Delete(imagePath);
            }

            TempData["Success"] = "Kateqoriya uğurla silindi!";
            return RedirectToAction(nameof(CategoryIndex));
        }
    }
}
