/* ~/Models/ViewModels/AccountEditVM.cs: */

using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels
{
    // Giriş etmiş istifadəçinin öz məlumatlarını dəyişdirməsi üçün ViewModel. Rol, status və qeydiyyat tarixi burada yoxdur ki, istifadəçi onları dəyişə bilməsin.
    public class AccountEditVM
    {
        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Ad daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "Ad çox uzundur!")]
        public string UserName { get; set; } = null!;

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Soyad daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "Soyad çox uzundur!")]
        public string UserSurname { get; set; } = null!;

        [Display(Name = "Doğum Tarixi")]
        [Required(ErrorMessage = "Doğum tarixi daxil edilməlidir!")]
        [DataType(DataType.Date)]
        public DateOnly UserDateOfBirth { get; set; }

        [Display(Name = "Cins")]
        [RegularExpression("^(Kişi|Qadın)$")]
        public string? UserSex { get; set; }

        [Display(Name = "FİN")]
        [Required(ErrorMessage = "FİN daxil edilməlidir!")]
        [StringLength(7, MinimumLength = 7, ErrorMessage = "FİN 7 simvoldan ibarət olmalıdır!")]
        [RegularExpression("^[A-Z0-9]{7}$")]
        public string UserPersonalNo { get; set; } = null!;

        [Display(Name = "E-poçt")]
        [Required(ErrorMessage = "E-poçt daxil edilməlidir!")]
        [StringLength(255, ErrorMessage = "E-poçt çox uzundur!")]
        [EmailAddress(ErrorMessage = "E-poçt düzgün formatda deyil!")]
        public string UserEmail { get; set; } = null!;

        [Display(Name = "Telefon Nömrəsi")]
        [Required(ErrorMessage = "Telefon nömrəsi daxil edilməlidir!")]
        [StringLength(20, ErrorMessage = "Telefon nömrəsi çox uzundur!")]
        [Phone(ErrorMessage = "Telefon nömrəsi düzgün formatda deyil!")]
        public string UserPhoneNo { get; set; } = null!;

        [Display(Name = "Ünvan")]
        [Required(ErrorMessage = "Ünvan daxil edilməlidir!")]
        [StringLength(255)]
        public string UserAddress { get; set; } = null!;

        [Display(Name = "İstifadəçi Adı")]
        [Required(ErrorMessage = "İstifadəçi adı daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "İstifadəçi adı çox uzundur!")]
        public string UserUsername { get; set; } = null!;

        // Şifrəni dəyişmək istəməyən istifadəçi aşağıdakı 3 sahəni boş buraxır. Cari şifrə yalnız yeni şifrə yazılanda yoxlanılır (Controller-də).
        [Display(Name = "Cari Şifrə")]
        [DataType(DataType.Password)]
        public string? CurrentPassword { get; set; }

        [Display(Name = "Yeni Şifrə")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifrə minimum 8 simvoldan ibarət olmalıdır!")]
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [Display(Name = "Yeni Şifrənin Təkrarı")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifrələr eyni deyil!")]
        public string? ConfirmPassword { get; set; }
    }
}
