/* ~/Models/ViewModels/SignInVM.cs: */

using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels
{
    public class SignInVM
    {
        [Display(Name = "İstifadəçi adı")]
        [Required(ErrorMessage = "İstifadəçi adı daxil edilməlidir!")]
        public string Username { get; set; } = null!;

        [Display(Name = "Şifrə")]
        [Required(ErrorMessage = "Şifrə daxil edilməlidir!")]
        public string Password { get; set; } = null!;
    }
}
