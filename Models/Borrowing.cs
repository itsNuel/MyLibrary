using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MyLibrary.Models
{
    public class Borrowing
    {
        public int BorrowingId { get; set; }

        public int StudentId { get; set; }
        [ValidateNever]
        public Student Student { get; set; } = null!;

        public int BookId { get; set; }
        [ValidateNever]
        public Book Book { get; set; } = null!;

        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}