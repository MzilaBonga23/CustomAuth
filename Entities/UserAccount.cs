using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace CustomAuth.Entities
{
    [Index(nameof(Email), IsUnique =true)]
    [Index(nameof(UserName), IsUnique = true)]
    [Index(nameof(Password), IsUnique = true)]
    public class UserAccount
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "First last is required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [MaxLength(20 , ErrorMessage = "max 20 chars allowed")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Username is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MaxLength(20, ErrorMessage = "Max 2 chars allowed")]
        public string Password { get; set; }  
    }
}
