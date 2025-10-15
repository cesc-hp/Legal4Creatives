using System;
using System.ComponentModel.DataAnnotations;

namespace Legal4Creatives.Areas.Admin.Models
{
    public class UserSubscriptionDetailViewModel
    {
        public string Id { get; set; }
        public DateTime SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }

        [Display(Name = "Subscription Status")]
        public short SubscriptionStatus { get; set; }

        [Display(Name = "User Email")]
        public string UserEmail { get; set; }

        [Display(Name = "Subscription Name")]
        public string SubscriptionName { get; set; }

        [Display(Name = "Recurring Interval")]
        public string RecurringInterval { get; set; }

        [Display(Name = "Subscription Start Date")]
        public string SubscriptionStartDateString { get; set; }
        
        [Display(Name = "Subscription End Date")]
        public string SubscriptionEndDateString { get; set; }

        [Display(Name = "Applied Promo Code")]
        public string PromoCode { get; set; }
        
        [Display(Name = "Subscription Amount")]
        public decimal SubscriptionAmount { get; set; }

        [Display(Name = "Discount Amount")]
        public decimal Discount { get; set; }

        [Display(Name = "Sub Amount")]
        public decimal SubAmount { get { return this.SubscriptionAmount - this.Discount; } }

    }
}
