/* ~/Models/ViewModels/CategoryVM.cs: */

using LibraryManagementSystem.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels
{
    public class CategoryVM
    {
        public int CategoryId { get; set; }

        [Display(Name = "Kateqoriyanın Adı")]
        [Required(ErrorMessage = "Kateqoriyanın adı daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "Kateqoriyanın adı çox uzundur!")]
        public string CategoryName { get; set; } = null!;

        [Display(Name = "Kateqoriyanın Təsviri")]
        public string? CategoryDescription { get; set; }

        [Display(Name = "Kateqoriya Aktivdir")]
        public bool CategoryIsActive { get; set; }

        [Display(Name = "Kateqoriyanın Əlavə Edilmə Tarixi")]
        public DateTime CategoryCreatedDate { get; set; }

        [Display(Name = "Kateqoriyanın Yenilənmə Tarixi")]
        public DateTime? CategoryUpdatedDate { get; set; }

        // Mövcud kateqoriya şəkilləri:
        public virtual ICollection<TblCategoryImage> TblCategoryImages { get; set; } = new List<TblCategoryImage>();

        // Kateqoriyaya aid kitablar:
        public virtual ICollection<TblBook> Books { get; set; } = new List<TblBook>();

        // Yeni şəkil yükləmək üçün:
        [Display(Name = "Kateqoriyanın Şəkli")]
        public IFormFile? ImageFile { get; set; }

        public string? CurrentImagePath { get; set; }

        // Şəkil silmə property-si:
        public bool DeleteImage { get; set; }
    }
}
