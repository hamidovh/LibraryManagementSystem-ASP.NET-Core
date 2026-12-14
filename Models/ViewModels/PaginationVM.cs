/* ~/Models/ViewModels/PaginationVM.cs: */

namespace LibraryManagementSystem.Models.ViewModels
{
    public class PaginationVM
    {
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        // Verilən səhifə nömrəsi üçün tam URL qaytaran funksiya (səhifə nömrəsini alıb həmin səhifənin URL-ni qaytarır):
        public Func<int, string> PageUrl { get; set; } = _ => "#";
    }
}
