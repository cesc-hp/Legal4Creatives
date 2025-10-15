using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class AdminProfileViewModel
    {
        public string Id { get; set; }
        [Display(Name = "First Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        [MinLength(2, ErrorMessage = "First Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,40}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "{0} is required.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        [MinLength(2, ErrorMessage = "Last Name cannot be less than 2 characters.")]
        [RegularExpression("^(?=.{1,40}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string LastName { get; set; }
        public string Email { get; set; }
        public string ProfileImage { get; set; }

        public IFormFile Image { get; set; }

    }
}
