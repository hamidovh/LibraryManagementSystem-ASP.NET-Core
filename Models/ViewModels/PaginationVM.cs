/* ~/Models/ViewModels/PaginationVM.cs: */

namespace LibraryManagementSystem.Models.ViewModels
{
    public class PaginationVM
    {
        public int CurrentPage { get; set; } // Hazırda açıq olan səhifə nömrəsin (cari səhifənin nömrəsi)

        public int TotalPages { get; set; } // Ümumi səhifə sayı

        // Verilən səhifə nömrəsi üçün onun linkini qaytaran funksiya (səhifə nömrəsini alıb həmin səhifənin URL-ni qaytarır (bir int alır bir string qaytarır)):
        public Func<int, string> PageUrl { get; set; } = _ => "#"; // Func həmişə nəsə qaytarır (Action isə heç nə qaytarmır (void)). Burada, = işarəsi ilə ilkin qiymət (default davranış) təyin olunur. => işarəsi özündən soldakı parametri alıb sağdakını qaytarır. _ funksiyanın int tipindəki ilkin parametrinin adıdır, səhifə nömrəsini təmsil edir. "#" funksiyanın default olaraq qaytaracağı linki təmsil edir, yəni məsələn, olmayan bir səhifə nömrəsinə kliklənərsə bu funksiya heç bir linkə getməyəcək, cari səhifə dəyişməyəcək ("#" funksiyanın ilkin qaytardığı linkdir, PageUrl kənardan təyin olunmasa, buttonlara klik edildikdə səhifə dəyişmir). Bu property-yə ilkin dəyər verilməsə funksiya null olar və xəta atardı, default lambda property-nin null olmasının qarşısını alır.
    }
}
