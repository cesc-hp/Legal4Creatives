using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Models
{
    /// <summary>
    /// Contact us View Model
    /// </summary>
    /// Created By :- Pranjal Chaudhari
    public class ContactUsViewModel
    {
        [Required(ErrorMessage = "{0} is required")]
        [Display(Name = "Name")]
        [MinLength(2, ErrorMessage = "Name cannot be less than 2 characters.")]
        [StringLength(100, ErrorMessage = "{0} cannot be longer than 100 characters.")]
        [RegularExpression("^(?=.{1,80}$)[a-zA-Z]+(?:[-'\\s][a-zA-Z]+)*$", ErrorMessage = "Please enter a valid {0}")]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "{0} is required")]
        [Display(Name = "Subject")]
        [StringLength(200, ErrorMessage = "{0} cannot be longer than 200 characters.")]
        public string Subject{ get; set; }

        [Required(ErrorMessage = "{0} is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email Address")]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "{0} is required")]
        [Display(Name = "Phone Number")]
        [MinLength(14, ErrorMessage = "Invalid Phone Number")]
        [MaxLength(14, ErrorMessage = "Invalid Phone Number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "{0} is required")]
        [Display(Name = "Message")]
        public string Message { get; set; }

    }
}
