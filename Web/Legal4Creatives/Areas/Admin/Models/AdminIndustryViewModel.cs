using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class AdminIndustryViewModel
    {
        public string Id { get; set; }

        [Display(Name = "Industry Name")]
        [Required(ErrorMessage = "{0} is required.")]
        public string IndustryName { get; set; }

        public sbyte Status { get; set; }


        /// <summary>
        /// Gets or sets the display order.
        /// </summary>
        /// <value>
        /// The display order.
        /// </value>
        [Display(Name = "Display Order")]
        [Required(ErrorMessage = "{0} is required.")]
        public int DisplayOrder { get; set; }
    }
}
