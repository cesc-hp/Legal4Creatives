using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class SubscriptionServicesViewModel
    {
        public string Id { get; set; }
        public string SubscriptionId { get; set; }
        [Display(Name = "Number of Phone Calls with Attorney")]
        [Required(ErrorMessage = "{0} is required.")]

        //public int NumberOfPhoneCalls { get; set; }
        //[Display(Name = "Number of Minutes for Phone Calls with Attorney")]
        //[Required(ErrorMessage = "{0} is required.")]


        public string NumberOfPhoneCalls { get; set; }
        [Display(Name = "Number of Minutes for Phone Calls with Attorney")]
        [Required(ErrorMessage = "{0} is required.")]
        public int NumberOfMins { get; set; }

        [Display(Name = "Number of Contract Reviews")]
        [Required(ErrorMessage = "{0} is required.")]
        public int NumberOfContractReview { get; set; }

        [Display(Name = "Subscription Name")]
        [Required(ErrorMessage = "{0} is required.")]
        public string SubscriptionName { get; set; }
    }
}
