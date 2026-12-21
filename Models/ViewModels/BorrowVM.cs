/* ~/Models/ViewModels/BorrowVM.cs: */

using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels
{
    public class BorrowVM
    {
        public int BorrowId { get; set; }

        [Display(Name = "İstifadəçi")]
        [Range(1, int.MaxValue, ErrorMessage = "İstifadəçi seçilməlidir!")]
        public int UserId { get; set; }

        [Display(Name = "Kitab")]
        [Range(1, int.MaxValue, ErrorMessage = "Kitab seçilməlidir!")]
        public int BookId { get; set; }

        // Kitabın icarəyə götürüldüyü tarix formdan gəlmir, DB-də default dəyərlə (SYSDATETIME()) yaranır və burada yalnız göstərmək üçündür:
        [Display(Name = "Kitabın İcarəyə Götürüldüyü Tarix")]
        public DateTime BorrowDate { get; set; }

        // <input type="date"> yalnız tarix göndərir, Controller bunu həmin günün sonuna (23:59:59) çevirir:
        [Display(Name = "Kitabın Qaytarılmalı Olduğu Son Tarix")]
        [Required(ErrorMessage = "Kitabın qaytarılmalı olduğu son tarix daxil edilməlidir!")]
        [DataType(DataType.Date)]
        public DateTime BorrowDueDate { get; set; }

        // Kitabın faktiki qaytarıldığı tarix (null olarsa kitab hələ qaytarılmayıb deməkdir):
        [Display(Name = "Kitabın Qaytarıldığı Tarix")]
        public DateTime? BorrowReturnDate { get; set; }

        // Aşağıdakı property-lər yalnız Index/Edit/Delete/Return səhifələrində göstərmək üçündür (DB-yə yazılmır, formdan gəlmir):
        public string? UserFullName { get; set; }

        public string? UserUsername { get; set; }

        public string? BookName { get; set; }

        public string? BookIsbn { get; set; }

        // İcarəyə bağlı cərimə varsa true, yoxdursa false:
        public bool HasFine { get; set; }

        // İcarəyə bağlı cərimənin məbləği (cərimə yoxdursa null):
        public decimal? FineAmount { get; set; }

        // Return səhifəsində göstərilir - kitabın gecikdiyi günlərin sayı:
        public int LateDays { get; set; }

        // Return səhifəsində göstərilir - kitabın gecikdiyi günlərə görə hesablanmış cərimə məbləği (LateDays * kitabın günlük cəriməsi):
        public decimal FinePreview { get; set; }

        // Status: qaytarılma tarixi null deyilsə - Qaytarılıb; null-dırsa və son tarix hələ çatmayıbsa - Aktiv; null-dırsa və son tarix artıq keçibsə - Gecikir:
        public string BorrowStatus
        {
            get
            {
                if (BorrowReturnDate.HasValue)
                {
                    return "Qaytarılıb";
                }

                return DateTime.Now > BorrowDueDate ? "Gecikir" : "Aktiv";
            }
        }
    }
}
