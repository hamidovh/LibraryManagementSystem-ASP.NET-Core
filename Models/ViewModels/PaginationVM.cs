/* ~/Models/ViewModels/PaginationVM.cs: */

namespace LibraryManagementSystem.Models.ViewModels
{
    public class PaginationVM
    {
        public int CurrentPage { get; set; } // Hazırda açıq olan səhifə nömrəsi (cari səhifənin nömrəsi)

        public int TotalPages { get; set; } // Ümumi səhifə sayı

        // Verilən səhifə nömrəsi üçün onun linkini qaytaran funksiya (səhifə nömrəsini alıb həmin səhifənin URL-ni qaytarır (bir int alır bir string qaytarır)):
        public Func<int, string> PageUrl { get; set; } = _ => "#"; // Verilən səhifə nömrəsi üçün həmin səhifənin linkini (URL-ni) qaytaran funksiya: int qəbul edir, string qaytarır. Func həmişə dəyər qaytarır, Action isə heç nə qaytarmır (void). = _ => "#" ilkin dəyərdir: _ səhifə nömrəsidir (istifadə olunmadığı üçün _ yazılıb), hər səhifə üçün "#" qaytarılır, yəni PageUrl kənardan verilməsə düymələrə klik səhifəni dəyişmir. İlkin dəyər olmasa PageUrl null olar və çağırılanda xəta atılardı.
    }
}
