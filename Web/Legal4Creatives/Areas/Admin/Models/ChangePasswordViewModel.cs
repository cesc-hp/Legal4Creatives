using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    /// <summary>
    /// Change Password ViewModel
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public class ChangePasswordViewModel
    {
        public string UserId { get; set; }

        [Display(Name = "Old Password")]
        [Required(ErrorMessage = "{0} is required.")]
        [DataType(DataType.Password)]

        public string OldPassword { get; set; }

        [Display(Name = "New Password")]
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Password cannot be longer than 20 characters and less than 6 characters")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-z\d!#$%&'()*+,-./:;<=>?@[\]^_`{|}~]{6,20}$", ErrorMessage = "Password should be minimum 6 and maximum 20 characters and should contain atleast one uppercase letter,one lowercase letter and one numeric value")]
        public string NewPassword { get; set; }


        [Display(Name = "Confirm password")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
        [Required(ErrorMessage = "{0} is required.")]
        public string ConfirmPassword { get; set; }

    }
}
