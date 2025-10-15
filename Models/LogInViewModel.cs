using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CustomAuth.Models
{
    public class LogInViewModel
    {
        [Required(ErrorMessage = "Username or Email is required")]
        [DisplayName("UserName or Email")]
        public string UserNameOrEmail { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "Min of 8 and Max 0f 20 chars allowed")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
