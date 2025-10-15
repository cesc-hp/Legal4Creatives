using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class AdminServiceViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Service Name")]
        public string ServiceName { get; set; }
        
        [Required(ErrorMessage = "{0} is required.")]
        public int Price { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Service Description")]
        public string ServiceDescription { get; set; }
        public short Status { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Industry Name")]
        public string IndustryId { get; set; }

        public short IsPaidService { get; set; }
    }
}
