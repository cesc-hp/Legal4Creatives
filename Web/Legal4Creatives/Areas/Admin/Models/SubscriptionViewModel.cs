using System;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class SubscriptionViewModel
    {
        public string Id { get; set; }

        [Display(Name="Product Id")]
        public string ProductId { get; set; }

        [Display(Name = "Price Id")]
        public string PriceId { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Subscription Name")]
        public string SubscriptionName { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        [Display(Name = "Recurring Interval")]
        public string RecurringInterval { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        public int Amount { get; set; }

        [Required(ErrorMessage = "{0} is required.")]
        public string Currency { get; set; }


        [Required(ErrorMessage = "{0} is required.")]
        public string Description { get; set; }

        public string Status { get; set; }


    }
}
