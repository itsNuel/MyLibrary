using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace MyLibrary.Models
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [PersonalData]
        [Required]
        public string LastName { get; set; } = string.Empty;
    }
}