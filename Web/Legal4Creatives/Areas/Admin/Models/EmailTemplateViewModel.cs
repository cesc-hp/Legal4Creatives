using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class EmailTemplateViewModel
    {
        public string Id { get; set; }

        [Display(Name = "Key")]
        [Required(ErrorMessage = "{0} is required.")]
        public string Key { get; set; }

        [Display(Name = "Title")]
        [Required(ErrorMessage = "{0} is required.")]
        public string Title { get; set; }

        [Display(Name = "Subject")]
        [Required(ErrorMessage = "{0} is required.")]
        public string Subject { get; set; }

        [Display(Name = "From email address")]
        [EmailAddress(ErrorMessage = "Please enter a valid email from email address")]
        [Required(ErrorMessage = "{0} is required.")]
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Please enter a valid from email address")]
        public string FromEmail { get; set; }

        [Display(Name = "From name")]
        [Required(ErrorMessage = "{0} is required.")]
        public string FromName { get; set; }

        [Display(Name = "Body")]
        [Required(ErrorMessage = "{0} is required.")]
        public string Body { get; set; }
        public sbyte Status { get; set; }
    }
}
