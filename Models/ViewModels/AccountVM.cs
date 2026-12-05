/* ~/Models/ViewModels/AccountVM.cs: */

namespace LibraryManagementSystem.Models.ViewModels
{
    public class AccountVM
    {
        public UserVM User { get; set; } = null!;
        public List<AccountBorrowVM> ActiveBorrows { get; set; } = new();
        public List<AccountBorrowVM> PastBorrows { get; set; } = new();
        public List<AccountFineVM> UnpaidFines { get; set; } = new();
        public List<AccountFineVM> PaidFines { get; set; } = new();
        public List<string> BookNames { get; set; } = new(); // Götürülmüş kitablar
        public int TotalBorrowCount { get; set; } // Bütün icarələrin sayı
        public decimal TotalPayable { get; set; } // Ödənilməli ümumi məbləğ
    }

    public class AccountBorrowVM
    {
        public string BookName { get; set; } = null!;
        public DateTime BorrowDate { get; set; }
        public DateTime BorrowDueDate { get; set; }
        public DateTime? BorrowReturnDate { get; set; }
        public decimal FinePerDay { get; set; }
        public int LateDays { get; set; }
        public decimal LateAmount { get; set; } // Hələ qaytarılmamış gecikən kitab üçün gündəlik yığılan məbləğ
    }

    public class AccountFineVM
    {
        public string BookName { get; set; } = null!;
        public string FineReason { get; set; } = null!;
        public DateTime FineDate { get; set; }
        public decimal FinePerDay { get; set; }
        public int LateDays { get; set; }
        public decimal FineAmount { get; set; }
        public DateTime? FinePaymentDate { get; set; }
    }
}
