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
        public virtual ICollection<TblAuthorImage> TblAuthorImages { get; set; } = new List<TblAuthorImage>(); // ICollection<T> T tipində obyektlərdən ibarət kolleksiyadır. = new List<T>() boş siyahı verir ki, property null olmasın. Interface-dən object yaratmaq olmur, ona görə onu implement edən List<T> class-ından object yaradılır.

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
