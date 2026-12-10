using System.ComponentModel.DataAnnotations;

namespace MyLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the book title.")]
        [StringLength(200, ErrorMessage = "The title cannot be longer than 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the author's name.")]
        [StringLength(100, ErrorMessage = "The author's name cannot be longer than 100 characters.")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a genre.")]
        [StringLength(50, ErrorMessage = "The genre cannot be longer than 50 characters.")]
        public string Genre { get; set; } = string.Empty;

        [Range(0.01, 1000.00, ErrorMessage = "The price must be between $0.01 and $1,000.00.")]
        [DataType(DataType.Currency)]
        public double Price { get; set; }
    }
}
