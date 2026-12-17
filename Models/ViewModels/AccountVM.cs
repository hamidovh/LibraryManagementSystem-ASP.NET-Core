/* ~/Models/ViewModels/AccountVM.cs: */

namespace LibraryManagementSystem.Models.ViewModels
{
    // Hesab səhifəsinin (Account.cshtml) bütün məlumatlarını bir yerdə saxlayan əsas ViewModel.
    // = new() boş siyahı yaradır ki, siyahı property-ləri heç vaxt null olmasın. = null! isə property-nin controller-də mütləq doldurulacağını bildirir (compiler xəbərdarlıq verməsin deyə).
    public class AccountVM
    {
        public UserVM User { get; set; } = null!; // Daxil olmuş istifadəçinin şəxsi məlumatları (şifrənin hash-i daxil deyil).
        public List<AccountBorrowVM> ActiveBorrows { get; set; } = new(); // Hələ qaytarılmamış icarələr (qaytarılma tarixi yoxdur).
        public List<AccountBorrowVM> PastBorrows { get; set; } = new(); // Artıq qaytarılmış icarələr.
        public List<AccountFineVM> UnpaidFines { get; set; } = new(); // Hələ ödənilməmiş cərimələr.
        public List<AccountFineVM> PaidFines { get; set; } = new(); // Ödənilmiş cərimələr.
        public List<string> BookNames { get; set; } = new(); // İstifadəçinin indiyədək götürdüyü kitabların adları (hər ad yalnız bir dəfə).
        public int TotalBorrowCount { get; set; } // Bütün icarələrin sayı (aktiv + keçmiş, eyni kitab təkrar götürülübsə hər biri ayrıca sayılır).
        public decimal TotalPayable { get; set; } // İstifadəçinin ödəməli olduğu ümumi məbləğ: aktiv icarələrin gecikmə borcu + ödənilməmiş cərimələrin cəmi.
    }

    // Aktiv və keçmiş icarələr cədvəlində bir sətri təmsil edir.
    public class AccountBorrowVM
    {
        public string BookName { get; set; } = null!; // Kitabın adı.
        public DateTime BorrowDate { get; set; } // Kitabın götürüldüyü tarix.
        public DateTime BorrowDueDate { get; set; } // Kitabın qaytarılmalı olduğu son tarix.
        public DateTime? BorrowReturnDate { get; set; } // Kitabın faktiki qaytarıldığı tarix (null olarsa kitab hələ qaytarılmayıb).
        public decimal FinePerDay { get; set; } // Kitab üçün bir günlük gecikmə cəriməsi.
        public int LateDays { get; set; } // Gecikən günlərin sayı (gecikmə yoxdursa 0).
        public decimal LateAmount { get; set; } // Gecikmə günlərinə görə indiyədək yığılmış borc: LateDays * FinePerDay (bir icarənin borcu).
    }

    // Ödənilməmiş və ödənilmiş cərimələr cədvəlində bir sətri təmsil edir.
    public class AccountFineVM
    {
        public string BookName { get; set; } = null!; // Cərimənin aid olduğu kitabın adı.
        public string FineReason { get; set; } = null!; // Cərimənin səbəbi ("Gecikir" və ya "İtirilib").
        public DateTime FineDate { get; set; } // Cərimənin yarandığı tarix.
        public decimal FinePerDay { get; set; } // Kitab üçün bir günlük gecikmə cəriməsi.
        public int LateDays { get; set; } // İcarə üzrə gecikən günlərin sayı.
        public decimal FineAmount { get; set; } // DB-də yazılmış cərimənin məbləği.
        public DateTime? FinePaymentDate { get; set; } // Cərimənin ödənildiyi tarix (null olarsa cərimə hələ ödənilməyib).
    }
}
