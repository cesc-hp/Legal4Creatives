using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Legal4Creatives.Models
{
    public class UserServiceViewModel
    {
        public List<CarteServiceViewModel> CarteServiceDetailList { get; set; }

    }

    public class CarteServiceViewModel
    {
        public string Id { get; set; }
        public string IndustryId { get; set; }
        public string ServiceName { get; set; }
        public int Price { get; set; }
        public string ServiceDescription { get; set; }
        public string IndustryName { get; set; }
        public bool IsServiceSelected { get; set; }
        // property to set service already purchased or not check bool for authenticated users
        public bool IsServiceAlreadyPurchased { get; set; }
        // display order for industries
        public int IndustryDisplayOrder { get; set; }
        public short IsPaidService { get; set; }
        public string AlternatePriceText { get; set; }
    }

    public class ServicePaymentSummaryViewModel
    {
        public decimal TotalPrice { get; set; }
        public decimal DiscountPrice { get; set; }
        public string PromoCode { get; set; }
        public bool IsPromoCodeApplied { get; set; }

        public string PromoCodeErrorString { get; set; }
        public List<CarteServiceViewModel> SelectedServiceRecords { get; set; }
    }

    public class ServicePaymentModel
    {
        public string SourceToken { get; set; }
        public List<string> SelectedServiceIds { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DiscountPrice { get; set; }
        public string PromoCode { get; set; }
        public bool IsPromoCodeApplied { get; set; }
        public string UserId { get; set; }
    }

    public class SubscriptionServicesPaymentSummaryViewModel
    {
        public decimal TotalPrice { get; set; }
        public List<CarteServiceViewModel> SelectedServiceRecords { get; set; }
        public string SelectedSubscription { get; set; }
        public decimal SelectedSubscriptionPrice { get; set; }
        public decimal SubscriptionDiscount { get; set; }
        public decimal ServiceDiscountPrice { get; set; }
        public string ProductId { get; set; }
        public string ServicePromoCode { get; set; }
        public string SubscriptionPromoCode { get; set; }
        public string SubscriptionCouponCodeId { get; set; }
        public string SubscriptionPromoCodeId { get; set; }
        public bool IsPromoCodeApplied { get; set; }
    }
   
    public class SubscriptionServicePaymentViewModel
    {
        public string SourceToken { get; set; }
        public List<string> SelectedServiceIds { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal SubscriptionPrice { get; set; }
        public string SelectedSubscriptionName { get; set; }
        public decimal SubscriptionDiscountPrice { get; set; }
        public decimal ServiceDiscountPrice { get; set; }
        public string SubscriptionPromoCode { get; set; }
        public string ServicePromoCode { get; set; }
        public string UserId { get; set; }
        public bool IsServicePromoCodeApplied { get; set; }
        public bool IsSubscriptionPromoCodeApplied { get; set; }
        public string SubscriptionCouponCodeId { get; set; }
        public string SubscriptionPromoCodeId { get; set; }
    }


}
