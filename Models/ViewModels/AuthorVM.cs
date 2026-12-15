/* ~/Models/ViewModels/AuthorVM.cs: */

using LibraryManagementSystem.Data.Entities;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels
{
    public class AuthorVM
    {
        public int AuthorId { get; set; }

        [Display(Name = "Müəllifin Adı")]
        [Required(ErrorMessage = "Müəllifin adı daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "Müəllifin adı çox uzundur!")]
        public string AuthorName { get; set; } = null!;

        [Display(Name = "Müəllifin Soyadı")]
        [Required(ErrorMessage = "Müəllifin soyadı daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "Müəllifin soyadı çox uzundur!")]
        public string AuthorSurname { get; set; } = null!;

        [Display(Name = "Müəllif Haqqında")]
        public string? AuthorInfo { get; set; }

        [Display(Name = "Müəllif Aktivdir")]
        public bool AuthorIsActive { get; set; }

        [Display(Name = "Müəllifin Əlavə Edilmə Tarixi")]
        public DateTime AuthorCreatedDate { get; set; }

        [Display(Name = "Müəllifin Yenilənmə Tarixi")]
        public DateTime? AuthorUpdatedDate { get; set; }

        // Mövcud müəllif şəkilləri (one-to-many property):
        public virtual ICollection<TblAuthorImage> TblAuthorImages { get; set; } = new List<TblAuthorImage>(); // ICollection<T> interface-ini miras alan class-lar onlara verilən tipdə olan objectlərdən ibarət kolleksiya saxlayırlar. =-dən sonrakı hissə null xətası gəlməsin deyə verilən ilkin dəyərdir (boş list). List<T> class-ı ICollection interface-indən miras alır, interface-dən object yaratmaq olmur, ona görə property-nin object-i List<T> class-ında saxlanılır.

        // Müəllifə aid kitablar:
        public virtual ICollection<TblBook> Books { get; set; } = new List<TblBook>();

        // Yeni şəkil yükləmək üçün:
        [Display(Name = "Müəllifin Şəkli")]
        public IFormFile? ImageFile { get; set; } // IFormFile ASP.NET Core-da HTTP request ilə göndərilən (istifadəçinin upload etmək üçün seçdiyi) faylı təmsil edir. ? işarəsi null qaytarıla biləcəyini göstərir.

        public string? CurrentImagePath { get; set; }

        // Şəkil silmə property-si:
        public bool DeleteImage { get; set; }

        // View-larda ad və soyadı birlikdə göstərmək üçün:
        public string AuthorFullName => $"{AuthorName} {AuthorSurname}";
    }
}
