/* ~/Models/ViewModels/UserVM.cs: */

using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels
{
    public class UserVM
    {
        public int UserId { get; set; }

        [Display(Name = "Ad")]
        [Required(ErrorMessage = "Ad daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "Ad çox uzundur!")]
        public string UserName { get; set; } = null!;

        [Display(Name = "Soyad")]
        [Required(ErrorMessage = "Soyad daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "Soyad çox uzundur!")]
        public string UserSurname { get; set; } = null!;

        // <input type="date"> DateOnly ilə işləyir (.NET):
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
        [StringLength(20), Phone(ErrorMessage = "Telefon nömrəsi düzgün formatda deyil!")] // DB VARCHAR(20)
        public string UserPhoneNo { get; set; } = null!;

        [Display(Name = "Ünvan")]
        [Required(ErrorMessage = "Ünvan daxil edilməlidir!")]
        [StringLength(255)]
        public string UserAddress { get; set; } = null!;

        [Display(Name = "İstifadəçi Adı")]
        [Required(ErrorMessage = "İstifadəçi adı daxil edilməlidir!")]
        [StringLength(100, ErrorMessage = "İstifadəçi adı çox uzundur!")]
        public string UserUsername { get; set; } = null!;

        // Şifrə VM-də hash şəklində saxlanılmır. Bu property yalnız formdan gələn açıq şifrə üçündür və DB-ə yazılmır, controllerdə hash-lənir.
        // [Required] yoxdur: Create-də controller məcburi yoxlayır, Edit-də boş buraxılsa mövcud şifrə dəyişmir.
        [Display(Name = "Şifrə")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Şifrə minimum 8 simvoldan ibarət olmalıdır!")]
        [DataType(DataType.Password)]
        public string? UserPassword { get; set; }

        [Display(Name = "Şifrənin Təkrarı")]
        [DataType(DataType.Password)]
        [Compare(nameof(UserPassword), ErrorMessage = "Şifrələr eyni deyil!")]
        public string? ConfirmPassword { get; set; }

        [Display(Name = "İstifadəçi Aktivdir")]
        public bool UserIsActive { get; set; }

        [Display(Name = "İstifadəçinin Qeydiyyat Tarixi")]
        public DateTime UserRegistrationDate { get; set; }

        [Display(Name = "İstifadəçinin Yenilənmə Tarixi")]
        public DateTime? UserUpdatedDate { get; set; }

        // Rol (FK) - Dropdown üçün rolların siyahısı  View-lara Controller-dən ViewBag.Roles ilə ötürülür:
        [Display(Name = "Rol")]
        [Range(1, int.MaxValue, ErrorMessage = "Rol seçilməlidir!")]
        public int RoleId { get; set; }

        // Index/Delete səhifələrində rolun adını göstərmək üçün:
        public string? RoleName { get; set; }

        // View-larda ad və soyadı birlikdə göstərmək üçün:
        public string UserFullName => $"{UserName} {UserSurname}";
    }
}
