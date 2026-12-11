namespace MyLibrary.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalStudents { get; set; }
        public int BorrowedBooks { get; set; }
        public int AvailableBooks => TotalBooks - BorrowedBooks;
        public int TotalBorrowings { get; set; }

        public IList<RecentBorrowingItem> RecentBorrowings { get; set; } = new List<RecentBorrowingItem>();
    }

    public class RecentBorrowingItem
    {
        public string StudentName { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public bool IsReturned => ReturnDate.HasValue;
    }
}