using System.ComponentModel.DataAnnotations;

namespace MyLibrary.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please enter the first name.")]
        [StringLength(50, ErrorMessage = "The first name cannot be longer than 50 characters.")]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the last name.")]
        [StringLength(50, ErrorMessage = "The last name cannot be longer than 50 characters.")]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter an email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(100, ErrorMessage = "The email address cannot be longer than 100 characters.")]
        public string Email { get; set; } = string.Empty;
    }
}
