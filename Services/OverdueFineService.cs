/* ~/Services/OverdueFineService.cs: */

using LibraryManagementSystem.Data;
using LibraryManagementSystem.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services
{
    // Arxa planda işləyən servis: hər saat gecikən icarələri yoxlayır, cərimə yoxdursa yaradır, varsa məbləğini yeniləyir (məbləğ hər yeni gecikmə günündə artır).
    // BackgroundService tətbiqlə birlikdə başlayır və tətbiq dayanana qədər işləyir.
    public class OverdueFineService : BackgroundService
    {
        // DbContext hər sorğu üçün yaranan (Scoped) servisdir, bu servis isə tətbiq boyu bir dəfə yaranır (Singleton). Ona görə DbContext birbaşa istənmir, hər yoxlamada yeni scope yaratmaq üçün IServiceScopeFactory istifadə olunur.
        private readonly IServiceScopeFactory _scopeFactory;

        public OverdueFineService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await UpdateFines(stoppingToken);
                }
                catch (Exception)
                {
                    // DB-yə qoşulmaq mümkün olmayanda tətbiq dayanmasın deyə xəta tutulur, növbəti saatda yenidən cəhd olunacaq.
                }

                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task UpdateFines(CancellationToken token)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<LMSdbContext>();

            var now = DateTime.Now;

            // Qaytarılmayıb və son tarixi keçib: icarə gecikir.
            var borrows = await context.TblBorrows.Include(b => b.Book).Include(b => b.TblFine).Where(b => b.BorrowReturnDate == null && b.BorrowDueDate < now).ToListAsync(token);

            foreach (var borrow in borrows)
            {
                int lateDays = (now.Date - borrow.BorrowDueDate.Date).Days;
                decimal fineAmount = lateDays * borrow.Book.BookFineAmount;

                // Kitabın günlük cəriməsi 0-dırsa cərimə yaradılmır:
                if (fineAmount <= 0)
                {
                    continue;
                }

                if (borrow.TblFine == null)
                {
                    // Hər icarəyə maksimum 1 cərimə ola bilər (UQ_tblFines_BorrowID), ona görə cərimə yalnız yoxdursa yaradılır:
                    borrow.TblFine = new TblFine { FineReason = "Gecikir", FineAmount = fineAmount, FineIsPaid = false };
                }
                else if (!borrow.TblFine.FineIsPaid && borrow.TblFine.FineReason == "Gecikir")
                {
                    // Ödənilməmiş gecikmə cəriməsinin məbləği hər gün artır:
                    borrow.TblFine.FineAmount = fineAmount;
                }
            }

            await context.SaveChangesAsync(token);
        }
    }
}
