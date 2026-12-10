using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MyLibrary.ViewModels
{
    public class BorrowingFormViewModel
    {
        [Required(ErrorMessage = "Please select a student.")]
        [Display(Name = "Student")]
        public int? StudentId { get; set; }

        [Required(ErrorMessage = "Please select a book.")]
        [Display(Name = "Book")]
        public int? BookId { get; set; }

        [ValidateNever]
        public IEnumerable<SelectListItem> Students { get; set; } = Enumerable.Empty<SelectListItem>();

        [ValidateNever]
        public IEnumerable<SelectListItem> Books { get; set; } = Enumerable.Empty<SelectListItem>();
    }
}