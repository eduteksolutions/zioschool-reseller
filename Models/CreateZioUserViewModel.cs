
using System.ComponentModel.DataAnnotations;

namespace ZioReseller.Models
{
    public class CreateZioUserViewModel
    {
        [Required(ErrorMessage = "Please enter user name")]
        [StringLength(50)]
        [Display(Name = "User Name")]
        public string UserName { get; set; } = "";

        [Required(ErrorMessage = "Please enter password")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6,
            ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Please enter login name")]
        [StringLength(50)]
        [Display(Name = "Login Name")]
        public string LoginName { get; set; } = "ADMIN";

        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email")]
        [StringLength(100)]
        [Display(Name = "Email ID")]
        public string EmailID { get; set; } = "";
    }
}