/* ~/Models/ViewModels/PaginationVM.cs: */

namespace LibraryManagementSystem.Models.ViewModels
{
    public class PaginationVM
    {
        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        // Verilən səhifə nömrəsi üçün tam URL qaytaran funksiya (səhifə nömrəsini alıb həmin səhifənin URL-ni qaytarır (bir int alır bir string qaytarır)):
        public Func<int, string> PageUrl { get; set; } = _ => "#"; // Func həmişə nəsə qaytarır (Action qaytara da bilər, qaytarmaya da). Burada, = işarəsi ilə ilkin qiymət (default davranış) təyin olunur. => işarəsi özündən soldakı parametri alıb sağdakını qaytarır. _ funksiyanın int tipindəki ilkin parametrinin adıdır, səhifə nömrəsini təmsil edir. "#" funksiyanın default olaraq qaytaracağı linki təmsil edir, yəni olmayan bir səhifə nömrəsinə kliklənərsə bu funksiya heç bir linkə getməyəcək. Bu property-yə ilkin dəyər verilməsə funksiya null olar və xəta qaytarardı, default lambda property-nin null olmasının qarşısını alır.
    }
}
