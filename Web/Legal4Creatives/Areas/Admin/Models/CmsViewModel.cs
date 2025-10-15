using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class CmsViewModel
    {
       // [HiddenInput(DisplayValue = false)]
        public string Id { get; set; }

        [Display(Name = "Key")]
        [Required(ErrorMessage = "{0} is required.")]
        public string Key { get; set; }

        [Display(Name = "Title")]
        [Required(ErrorMessage = "{0} is required.")]
        public string Title { get; set; }

        [Display(Name = "Content")]
        [Required(ErrorMessage = "{0} is required.")]
        public string Content { get; set; }

        [Display(Name = "Meta Keyword")]
        [Required(ErrorMessage = "{0} is required.")]
        public string MetaKeyword { get; set; }

        [Display(Name = "Meta Description")]
        [Required(ErrorMessage = "{0} is required.")]
        public string MetaDescription { get; set; }
        public sbyte Status { get; set; }
    }
}
