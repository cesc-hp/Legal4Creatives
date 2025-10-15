using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Stripe_Payment;
using Legal4Creatives.Service.Contract.Stripe_Payment;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Stripe_Payment
{
    /// <summary>
    /// Stripe Payment Service
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public class StripePaymentService : BaseService, IStripePaymentService
    {

        #region || *** Private Variables *** ||
        private readonly StripeSettings _stripeSettings;
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public StripePaymentService(IOptionsSnapshot<StripeSettings> stripeSettings, LCContext lCContext,
            IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _stripeSettings = stripeSettings.Value;
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Get User Next Subscription Payment Date
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        public ResponseData<DateTime> GetUserNextSubscriptionPaymentDate(string userStripeSubscriptionId)
        {
            var response = new ResponseData<DateTime>();
            // get Subscription API Key
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            try
            {
                // get subscription data of user
                var service = new SubscriptionService();
                var data = service.Get(userStripeSubscriptionId);
                if (data != null)
                {
                    response.Data = data.CurrentPeriodEnd;
                    response.Status = true;
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Cancel user subscription from strip
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        public ResponseData<string> CancelUserSubsriptionFromStrip(string userStripeSubscriptionId)
        {
            var response = new ResponseData<string>();
            // get Subscription API Key
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            try
            {
                // get subscription data of user
                var service = new SubscriptionService();
                var data = service.Cancel(userStripeSubscriptionId);
                if (data != null)
                {
                    response.Data = data.Status;
                    response.Status = true;
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Cancel User Incompleted or payment failed at subscription creation phase
        /// also de attached failed transaction card
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        public ResponseData<string> CancelUserSubsriptionFromStripIfPaymentFailedOrIncomplete(string userStripeSubscriptionId)
        {
            var response = new ResponseData<string>();
            // get Subscription API Key
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            try
            {
                // get subscription data of user
                var service = new SubscriptionService();
                var data = service.Cancel(userStripeSubscriptionId);
                if (data != null)
                {
                    response.Data = data.Status;
                    response.Status = true;
                    // detached the card
                    var paymentMethodService = new PaymentMethodService();
                    paymentMethodService.Detach(data.DefaultPaymentMethodId);
                }
                else
                {
                    response.Status = false;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }



        /// <summary>
        /// Make Payment Service Side
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        public ResponseData<string> CreateStripeCustomerId(string email, string userId)
        {
            var response = new ResponseData<string>();
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            try
            {
                var customerOptions = new CustomerCreateOptions
                {
                    Email = email,
                    Description = "customer id for email " + email
                };
                var customerService = new CustomerService();
                Customer customer = customerService.Create(customerOptions);
                response.Data = customer.Id;
                response.Status = true;
                // update user table for stripe customer id
                var user = _lCContext.AspNetUsers.Where(x => x.Id == userId).FirstOrDefault();
                if (user != null)
                {
                    user.StripeCustomerId = response.Data;
                    _lCContext.Update(user);
                    _lCContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                response.Status = true;
                response.Message = ex.Message;
            }
            return response;
        }




        /// <summary>
        /// Make Payment Service Side
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        public ResponseData<bool> MakePaymentForService(ServiceMakePaymentModel model)
        {
            var response = new ResponseData<bool>();
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            try
            {
                // get user stripe customer Id, if not create customer stripe id
                var userData = _lCContext.AspNetUsers.Where(x => x.Id == model.UserId).Select(x => new
                {
                    StripeId = x.StripeCustomerId,
                    UserEmail = x.Email
                }).FirstOrDefault();
                if (string.IsNullOrEmpty(userData.StripeId))
                {
                    // create customer stripe id
                    model.StripeCustomerId = CreateStripeCustomerId(userData.UserEmail, model.UserId).Data;
                }
                else
                {
                    model.StripeCustomerId = userData.StripeId;
                }

                if (!string.IsNullOrEmpty(model.StripeCustomerId))
                {
                    // make payment using Payment intent, Payment method
                    var options = new PaymentIntentCreateOptions()
                    {
                        Amount = Convert.ToInt32(model.TotalPrice * 100),
                        Currency = CurrencyConstant.USCurrencyCode,
                        Confirm = true,
                        Customer = model.StripeCustomerId,
                        PaymentMethod = model.SourceToken,
                        Description = !model.IsPromoCodeApplied ? "Payment for service purchase" : $"Payment for service purchase has been done with Promo Code applied = {model.PromoCode} and Discount amount availed = discount amount ${model.DiscountPrice}"
                    };
                    var service = new PaymentIntentService();
                    var paymentData = service.Create(options);
                    // if payment succedded insert transactiond detail to table
                    if (paymentData.Status == "succeeded")
                    {
                        // store data to table
                        var paymentTransaction = new PaymentTransaction()
                        {
                            Id = Guid.NewGuid().ToString(),
                            PaymentIntentId = paymentData.Id,
                            UserId = model.UserId,
                            AmoundPaid = model.TotalPrice,
                            PromoCode = model.PromoCode,
                            Discount = model.DiscountPrice,
                            PaymentStatus = paymentData.Status,
                            PaymentType = PaymentType.PaidByCard,
                            Status = (short)Status.Completed,
                            CreatedBy = model.UserId,
                            UpdatedBy = model.UserId,
                            CreatedOn = DateTime.UtcNow,
                            UpdatedOn = DateTime.UtcNow
                        };
                        _lCContext.PaymentTransaction.Add(paymentTransaction);

                        // Add user service purchase details to the user service purchase table
                        if (model.SelectedServiceIds.Count > 0)
                        {
                            foreach (var item in model.SelectedServiceIds)
                            {
                                var servicePurchase = new UserServicePurchaseDetails()
                                {
                                    Id = Guid.NewGuid().ToString(),
                                    UserId = model.UserId,
                                    ServiceId = item,
                                    Status = (short)Status.Active,
                                    CreatedBy = model.UserId,
                                    UpdatedBy = model.UserId,
                                    CreatedOn = DateTime.UtcNow,
                                    UpdatedOn = DateTime.UtcNow
                                };
                                _lCContext.UserServicePurchaseDetails.Add(servicePurchase);
                            }
                        }
                        _lCContext.SaveChanges();
                        response.Data = true;
                        response.Status = true;
                        response.Message = "Payment done successfully";
                    }
                    else
                    {
                        response.Status = false;
                        response.Message = "Payment not done";
                    }
                }

            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// Create User Subscribtion plan/service
        /// Created By:- Pranjal Chaudhari
        /// </summary>
        public ResponseData<bool> CreateUserSubscriptionService(SubscriptionServicePaymentModel model)
        {
            var response = new ResponseData<bool>();
            var subscriptionCreationRespone = false;
            var servicePurchaseResponse = false;
            var subscriptionChangeCreationResponse = false;
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            try
            {
                // get user stripe customer Id, if not create customer stripe id
                var userData = _lCContext.AspNetUsers.Where(x => x.Id == model.UserId).Select(x => new
                {
                    StripeId = x.StripeCustomerId,
                    UserEmail = x.Email
                }).FirstOrDefault();
                if (string.IsNullOrEmpty(userData.StripeId))
                {
                    // create customer stripe id
                    model.StripeCustomerId = CreateStripeCustomerId(userData.UserEmail, model.UserId).Data;
                }
                else
                {
                    model.StripeCustomerId = userData.StripeId;
                }

                if (!string.IsNullOrEmpty(model.StripeCustomerId))
                {
                    // if subscription not null create user with subscription plan
                    if (!string.IsNullOrEmpty(model.SelectedSubscriptionName))
                    {
                        // check if user has any current active subscription, if yes cancel it and upgrade to new
                        var userSubscriptionData = _lCContext.UserSubscriptionDetails.Where(x => x.UserId == model.UserId && x.SubscriptionStatus == (short)Status.Active)
                                                   .Select(x => x.StripeUserSubscribeId).FirstOrDefault();
                        if (!string.IsNullOrEmpty(userSubscriptionData))
                        {
                            // cancel user current subscription first
                            var cancelStatus = CancelUserSubsriptionFromStrip(userSubscriptionData);
                            if (cancelStatus.Data == "canceled")
                            {
                                // now subscribe user to the new plan
                                var subscriptionPriceIdForSelectedSubscription = _lCContext.Subscription.Where(x => x.SubscriptionName.ToLower() == model.SelectedSubscriptionName.ToLower())
                                                                      .Select(x => x.PriceId).FirstOrDefault();
                                // attach Payment method to the customer 
                                var paymentAttachOptions = new PaymentMethodAttachOptions
                                {
                                    Customer = model.StripeCustomerId,

                                };
                                var paymentAttachService = new PaymentMethodService();
                                var paymentMethod = paymentAttachService.Attach(model.SourceToken, paymentAttachOptions);
                                if (!string.IsNullOrEmpty(paymentMethod.Id))
                                {

                                    
                                    // if payment method id created then create the subscription for the customer id
                                    var subscriptionCreateOptions = new SubscriptionCreateOptions()
                                    {

                                        DefaultPaymentMethod = paymentMethod.Id,
                                        Customer = model.StripeCustomerId,

                                        Items = new List<SubscriptionItemOptions>
                                        {
                                            new SubscriptionItemOptions
                                            {
                                                Price = subscriptionPriceIdForSelectedSubscription
                                            }
                                        }
                                    };
                                    if (!string.IsNullOrWhiteSpace(model.SubscriptionCouponCodeId) && !string.IsNullOrWhiteSpace(model.SubscriptionPromoCodeId))
                                    {
                                        subscriptionCreateOptions.PromotionCode = model.SubscriptionPromoCodeId;
                                        // subscriptionCreateOptions.Coupon = model.SubscriptionCouponCodeId;
                                        Dictionary<string, string> myDict =           new Dictionary<string, string>();
                                        myDict.Add(nameof(model.SubscriptionPromoCode), model.SubscriptionPromoCode);
                                        myDict.Add(nameof(model.SubscriptionDiscountPrice), model.SubscriptionDiscountPrice.ToString());
                                        subscriptionCreateOptions.Metadata = myDict;
                                    }
                                    var subscriptionService = new SubscriptionService();
                                    var subscriptionResponseData = subscriptionService.Create(subscriptionCreateOptions);
                                    if (subscriptionResponseData != null)
                                    {
                                        if (subscriptionResponseData.Status == "active")
                                        {
                                            subscriptionChangeCreationResponse = true;
                                            response.Data = true;
                                            response.Status = true;
                                            response.Message = "Subscription plan changed successfully";
                                        }
                                        else
                                        {
                                            response.Data = false;
                                            response.Status = false;
                                            response.Message = "Payment Not Done please check your card";
                                        }
                                    }
                                    else
                                    {
                                        response.Data = false;
                                        response.Status = false;
                                        response.Message = "Payment Not Done please check your card";
                                    }
                                }
                                else
                                {
                                    response.Data = false;
                                    response.Status = false;
                                    response.Message = "Payment method not attached";
                                }
                            }
                            else
                            {
                                response.Status = false;
                                response.Message = "Exisitng Plan not cancelled, please contact support to check issue";
                            }
                        }
                        else
                        {
                            // User dont have any current subscription active going on so subscribe to new plan
                            var subscriptionPriceIdForSelectedSubscription = _lCContext.Subscription.Where(x => x.SubscriptionName.ToLower() == model.SelectedSubscriptionName.ToLower())
                                                                        .Select(x => x.PriceId).FirstOrDefault();
                            // attach Payment method to the customer 
                            var paymentAttachOptions = new PaymentMethodAttachOptions
                            {
                                Customer = model.StripeCustomerId,

                            };
                            var paymentAttachService = new PaymentMethodService();
                            var paymentMethod = paymentAttachService.Attach(model.SourceToken, paymentAttachOptions);
                            if (!string.IsNullOrEmpty(paymentMethod.Id))
                            {
                                // if payment method id created then create the subscription for the customer id
                                var subscriptionCreateOptions = new SubscriptionCreateOptions()
                                {
                                    //PromotionCode = "promo_1K69X4HeT7tHt30sQCfkAc3K",
                                    DefaultPaymentMethod = paymentMethod.Id,
                                    Customer = model.StripeCustomerId,
                                    Items = new List<SubscriptionItemOptions>
                                    {
                                        new SubscriptionItemOptions
                                        {
                                            Price = subscriptionPriceIdForSelectedSubscription
                                        }
                                    }
                                };
                                if ( !string.IsNullOrWhiteSpace(model.SubscriptionCouponCodeId) && !string.IsNullOrWhiteSpace(model.SubscriptionPromoCodeId))
                                {
                                    subscriptionCreateOptions.PromotionCode = model.SubscriptionPromoCodeId;
                                    //subscriptionCreateOptions.Coupon = model.SubscriptionCouponCodeId;
                                    Dictionary<string, string> myDict = new Dictionary<string, string>();
                                    myDict.Add(nameof(model.SubscriptionPromoCode), model.SubscriptionPromoCode);
                                    myDict.Add(nameof(model.SubscriptionDiscountPrice), model.SubscriptionDiscountPrice.ToString());
                                    subscriptionCreateOptions.Metadata = myDict;
                                }
                                var subscriptionService = new SubscriptionService();
                                var subscriptionResponseData = subscriptionService.Create(subscriptionCreateOptions);
                                if (subscriptionResponseData != null)
                                {
                                    if (subscriptionResponseData.Status == "active")
                                    {
                                        subscriptionCreationRespone = true;
                                        response.Data = true;
                                        response.Status = true;
                                        response.Message = "Subscription Created Successfully";
                                    }
                                    else
                                    {
                                        response.Data = false;
                                        response.Status = false;
                                        response.Message = "Payment Not Done please check your card";
                                    }
                                }
                                else
                                {
                                    response.Data = false;
                                    response.Status = false;
                                    response.Message = "Payment Not Done please check your card";
                                }
                            }
                            else
                            {
                                response.Data = false;
                                response.Status = false;
                                response.Message = "Payment method not attached";
                            }
                        }
                    }

                    // if service ids are selected then do the payment intent create and charge customer for the services
                    if (model.SelectedServiceIds != null)
                    {
                        if (model.SelectedServiceIds.Count > 0)
                        {
                            // If total price of services is 0 it means user has only selected free services
                            if (model.TotalPrice > 0)
                            {
                                // Set total price = total price - subscription price
                                model.TotalPrice = model.TotalPrice - model.SubscriptionPrice;
                                // make payment using Payment intent, Payment method
                                var msg = "Payment for service purchase";
                                if (model.IsSubscriptionPromoCodeApplied && model.IsServicePromoCodeApplied)
                                {
                                    msg = $"Payment for subscription purchase has been done with Subscription Promo Code applied = {model.SubscriptionPromoCode} and Subscription Discount amount availed = discount amount ${model.SubscriptionDiscountPrice}" +
                                        $",And Payment for services purchase has been done with Service Promo Code applied = {model.ServicePromoCode} and Service Discount amount availed = discount amount ${model.ServiceDiscountPrice}";
                                }
                                else
                                {
                                    if (model.IsSubscriptionPromoCodeApplied)
                                    {
                                        msg = $"Payment for subscription purchase has been done with Subscription Promo Code applied = {model.SubscriptionPromoCode} and Subscription Discount amount availed = discount amount ${model.SubscriptionDiscountPrice}";
                                    }
                                    if (model.IsServicePromoCodeApplied)
                                    {
                                        msg = $",And Payment for services purchase has been done with Service Promo Code applied = {model.ServicePromoCode} and Service Discount amount availed = discount amount ${model.ServiceDiscountPrice}";
                                    }
                                }

                                var options = new PaymentIntentCreateOptions()
                                {
                                    Amount = Convert.ToInt32(model.TotalPrice * 100),
                                    Currency = CurrencyConstant.USCurrencyCode,
                                    Confirm = true,
                                    Customer = model.StripeCustomerId,
                                    PaymentMethod = model.SourceToken,
                                    Description = msg
                                };
                                var service = new PaymentIntentService();
                                var paymentData = service.Create(options);
                                // if payment succedded insert transactiond detail to table
                                if (paymentData.Status == "succeeded")
                                {
                                    servicePurchaseResponse = true;
                                    // store data to table
                                    var paymentTransaction = new PaymentTransaction()
                                    {
                                        Id = Guid.NewGuid().ToString(),
                                        PaymentIntentId = paymentData.Id,
                                        UserId = model.UserId,
                                        AmoundPaid = model.TotalPrice,
                                        Discount = model.ServiceDiscountPrice ,
                                        PromoCode = model.ServicePromoCode,
                                        PaymentStatus = paymentData.Status,
                                        PaymentType = PaymentType.PaidByCard,
                                        Status = (short)Status.Completed,
                                        CreatedBy = model.UserId,
                                        UpdatedBy = model.UserId,
                                        CreatedOn = DateTime.UtcNow,
                                        UpdatedOn = DateTime.UtcNow,
                                    };
                                    _lCContext.PaymentTransaction.Add(paymentTransaction);

                                    // Add user service purchase details to the user service purchase table
                                    if (model.SelectedServiceIds.Count > 0)
                                    {
                                        foreach (var item in model.SelectedServiceIds)
                                        {
                                            var servicePurchase = new UserServicePurchaseDetails()
                                            {
                                                Id = Guid.NewGuid().ToString(),
                                                UserId = model.UserId,
                                                ServiceId = item,
                                                Status = (short)Status.Active,
                                                CreatedBy = model.UserId,
                                                UpdatedBy = model.UserId,
                                                CreatedOn = DateTime.UtcNow,
                                                UpdatedOn = DateTime.UtcNow
                                            };
                                            _lCContext.UserServicePurchaseDetails.Add(servicePurchase);
                                        }
                                    }
                                    _lCContext.SaveChanges();
                                    response.Data = true;
                                    response.Status = true;
                                    response.Message = "Payment done successfully";
                                }
                                else
                                {
                                    response.Status = false;
                                    response.Message = "Payment not done check your entered card details";
                                }
                            }
                            else
                            {
                                // add free services to the user service purchase and bypass stripe payment 
                                if (model.SelectedServiceIds.Count > 0)
                                {
                                    foreach (var item in model.SelectedServiceIds)
                                    {
                                        var servicePurchase = new UserServicePurchaseDetails()
                                        {
                                            Id = Guid.NewGuid().ToString(),
                                            UserId = model.UserId,
                                            ServiceId = item,
                                            Status = (short)Status.Active,
                                            CreatedBy = model.UserId,
                                            UpdatedBy = model.UserId,
                                            CreatedOn = DateTime.UtcNow,
                                            UpdatedOn = DateTime.UtcNow
                                        };
                                        _lCContext.UserServicePurchaseDetails.Add(servicePurchase);
                                    }
                                }
                                _lCContext.SaveChanges();
                                response.Data = true;
                                response.Status = true;
                                response.Message = "Payment done successfully";
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            if (subscriptionCreationRespone && servicePurchaseResponse)
            {
                response.Message = "Subscription Plan created and your service payment has been processed";
            }
            else if (subscriptionCreationRespone)
            {
                response.Message = "Subscription Plan created successfully";
            }
            else if (servicePurchaseResponse)
            {
                response.Message = "Your service payment has been processed";
            }
            else if (subscriptionChangeCreationResponse && servicePurchaseResponse)
            {
                response.Message = "Subscription plan changed successfully and your payment has been processed";
            }
            else if (subscriptionChangeCreationResponse)
            {
                response.Message = "Subscription plan changed successfully";
            }
            return response;
        }
        #endregion


        public ResponseData<PromoCodePaymentModel> GetPromoCodeDetails(string promocode, decimal totalprice)
        {
            var response = new ResponseData<PromoCodePaymentModel>();
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            try
            {
                response.Data = new PromoCodePaymentModel()
                {
                    DiscountPrice = 0,
                    TotalPrice = totalprice,
                };
                var options = new PromotionCodeListOptions
                {
                    Code = promocode
                };

                options.AddExpand("data.coupon.applies_to");
                var service = new PromotionCodeService();
                StripeList<PromotionCode> promotionCodes = service.List(
                  options
                );

                if (promotionCodes.Data.Count == 0)
                {
                    response.Message = "Invalid Promo Code";
                    response.Status = false;
                    return response;

                }
                if (options.Active == false)
                {
                    response.Message = "Inactive Promo Code";
                    response.Status = false;
                    return response;
                }
                var promotionCode = promotionCodes.Data.FirstOrDefault();
                if (promotionCode.ExpiresAt.HasValue)
                {
                    if (promotionCode.ExpiresAt < DateTime.Now)
                    {
                        response.Message = "Promo Code Expired";
                        response.Status = false;
                        return response;
                    }
                }

                // check applies to
                if (promotionCode.Coupon.AppliesTo != null )
                {
                    response.Message = "Invalid Promo Code";
                    response.Status = false;
                    return response;
                }
                if ((totalprice*100) < promotionCode.Restrictions.MinimumAmount && promotionCode.Restrictions.MinimumAmount.HasValue)
                {
                    response.Message = "Invalid Promo Code";
                    response.Status = false;
                    return response;
                }
                response.Data.DiscountPrice = GetDiscountPrice(totalprice, promotionCode.Coupon.PercentOff ?? 0);
                response.Message = "Promo Code Applied";
                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }
        public ResponseData<PromoCodePaymentModel> GetSubscriptionPromoCodeDetails(string productId, string promocode, decimal totalprice)
        {
            var response = new ResponseData<PromoCodePaymentModel>();
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
            try
            {
                response.Data = new PromoCodePaymentModel()
                {
                    DiscountPrice = 0,
                    TotalPrice = totalprice,
                    ProductId = productId
                };
                var options = new PromotionCodeListOptions
                {
                    Code = promocode,
                    Active = true
                };
                options.AddExpand("data.coupon.applies_to");
                var service = new PromotionCodeService();
                StripeList<PromotionCode> promotionCodes = service.List(
                  options
                );

                if (promotionCodes.Data.Count == 0)
                {
                    response.Message = "Invalid Promo Code";
                    response.Status = false;
                    return response;

                }
                if (!promotionCodes.Data.Any())
                {
                    response.Message = "Invalid Promo Code";
                    response.Status = false;
                    return response;
                }
                if (options.Active == false)
                {
                    response.Message = "Inactive Promo Code";
                    response.Status = false;
                    return response;
                }
                var promotionCode = promotionCodes.Data.FirstOrDefault();
                if (promotionCode == null || promotionCode.Coupon == null)
                {
                    response.Message = "Invalid Promo Code";
                    response.Status = false;
                    return response;
                }
                if (promotionCode.ExpiresAt.HasValue)
                {
                    if (promotionCode.ExpiresAt < DateTime.Now)
                    {
                        response.Message = "Promo Code Expired";
                        response.Status = false;
                        return response;
                    }
                }
                if (promotionCode != null
                    && ((totalprice*100) >= promotionCode.Restrictions.MinimumAmount || !promotionCode.Restrictions.MinimumAmount.HasValue)
                    && promotionCode.Coupon != null
                    && promotionCode.Coupon.AppliesTo != null
                    && promotionCode.Coupon.AppliesTo.Products.Any(w => w == productId)
                    )
                {
                    response.Data.CouponId = promotionCode.Coupon.Id;
                    response.Data.PromoCodeId = promotionCode.Id;
                    response.Data.DiscountPrice = GetDiscountPrice(totalprice, promotionCode.Coupon.PercentOff ?? 0);
                    response.Data.IsPromoCodeApplied = true;
                    response.Message = "Promo Code Applied";
                    response.Status = true;
                    return response;
                }
                response.Message = "Invalid Promo Code";
                response.Status = false;
                return response;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }
        private decimal GetDiscountPrice(decimal totalPrice, decimal pecentage)
        {
            return (totalPrice * pecentage) / 100;
        }
    }
}
