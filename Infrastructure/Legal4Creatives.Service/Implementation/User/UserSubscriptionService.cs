using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.Stripe_Payment;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// User Subscription service 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class UserSubscriptionService : BaseService, IUserSubscriptionService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        private readonly IStripePaymentService _stripePaymentService;
        private readonly IWorkFlowEmailUserService _workFlowEmailUserService;
        #endregion

        #region || *** CTOR *** ||
        public UserSubscriptionService(LCContext lCContext,
            IStripePaymentService stripePaymentService, IWorkFlowEmailUserService workFlowEmailUserService, IHttpContextAccessor httpContextAccesor
            ) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
            _workFlowEmailUserService = workFlowEmailUserService;
            _stripePaymentService = stripePaymentService;
        }
        #endregion

        #region || *** Methods *** ||

        /// <summary>
        /// Get User Subscription Details
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public async Task<ResponseData<UserSubscriptionDetailsModel>> GetUserSubscriptionDetails(string id)
        {
            var response = new ResponseData<UserSubscriptionDetailsModel>();
            try
            {
                var userSubscriptionData = await _lCContext.UserSubscriptionDetails
                    .Include(x => x.Subscription).ThenInclude(x => x.SubscriptionServices)
                    .Where(x => x.UserId == id && x.SubscriptionStatus == (short)Status.Active).Select(x => new
                    {
                        UserSubscriptionDetailId = x.Id,
                        UserId = x.UserId,
                        SubscriptionName = x.Subscription.SubscriptionName,
                        Amount = x.Subscription.Amount,
                        DiscountPrice = x.DiscountPrice ?? 0,
                        Description = x.Subscription.Description,
                        StripeUserSubscriptionId = x.StripeUserSubscribeId,
                        NumberOfMins = x.Subscription.SubscriptionServices.Select(x => x.NumberOfMins).FirstOrDefault(),
                        NumberOfPhoneCalls = x.Subscription.SubscriptionServices.Select(x => x.NumberOfPhoneCalls).FirstOrDefault(),
                        NumberOfContractReview = x.Subscription.SubscriptionServices.Select(x => x.NumberOfContractReview).FirstOrDefault()
                    }).FirstOrDefaultAsync();
                // get User stripe subscription Next payment date
                var stripeData = _stripePaymentService.GetUserNextSubscriptionPaymentDate(userSubscriptionData.StripeUserSubscriptionId);
                var domainModel = userSubscriptionData.ToType<UserSubscriptionDetailsModel>();
                domainModel.Amount -= domainModel.DiscountPrice;
                if (stripeData != null)
                {
                    domainModel.SubscriptionNextPaymentDate = stripeData.Data;
                }
                response.Data = domainModel;
                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Status = false;
            }
            return response;
        }

        /// <summary>
        /// cancel user current subscription
        /// </summary>
        /// <param name="userSubscriptionDetailId">The identifier.</param>
        /// <returns>bool</returns>
        public ResponseData<bool> CancelUserSubscription(string userSubscriptionDetailId)
        {
            var response = new ResponseData<bool>();
            try
            {
                var userSubscriptionData = _lCContext.UserSubscriptionDetails
                       .Include(x => x.User).Where(x => x.Id == userSubscriptionDetailId).FirstOrDefault();
                if (userSubscriptionData != null)
                {
                    var cancelSubscription = _stripePaymentService.CancelUserSubsriptionFromStrip(userSubscriptionData.StripeUserSubscribeId);
                    if (cancelSubscription.Status)
                    {
                        if (cancelSubscription.Data == StripePaymentConstants.StripeSubscriptionStatusCancelled)
                        {
                            // subscription cancelled successfully. now update the user subscription detail table
                            userSubscriptionData.SubscriptionStatus = (short)Status.Cancelled;
                            userSubscriptionData.UpdatedOn = DateTime.UtcNow;
                            userSubscriptionData.UpdatedBy = userSubscriptionData.User.Email;
                            userSubscriptionData.SubscriptionEndDate = DateTime.UtcNow;
                            _lCContext.Update(userSubscriptionData);
                            _lCContext.SaveChanges();
                            response.Data = true;
                            response.Status = true;
                        }
                    }
                    else
                    {
                        response.Status = false;
                        response.Message = "Invalid Subscription";
                    }
                }
                else
                {
                    response.Status = false;
                    response.Message = "Subscription Details not found";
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
        /// Get User Subscription Details and current plan/ if not authenticate then only subscriptions list
        /// </summary>
        public ResponseData<SubscriptionDataListModel> GetSubscriptionDetailsListWithUserCurrentPlan(string userId)
        {
            var response = new ResponseData<SubscriptionDataListModel>();
            response.Data = new SubscriptionDataListModel();
            try
            {
                // active subscriptions list
                var subscriptionList = _lCContext.Subscription.Include(x => x.SubscriptionServices).Where(x => x.Status == (short)Status.Active)
                   .OrderBy(x => x.DisplayOrder).AsQueryable();
                var subscriptionDataList = subscriptionList.Select(x => new SubscriptionDataModel
                {
                    SubscriptionId = x.Id,
                    ProductId = x.ProductId,
                    SubscriptionPrice = x.Amount,
                    SubscriptionName = x.SubscriptionName,
                    NumberOfMins = x.SubscriptionServices.Select(x => x.NumberOfMins).FirstOrDefault(),
                    NumberOfPhoneCalls = x.SubscriptionServices.Select(x => x.NumberOfPhoneCalls).FirstOrDefault(),
                    NumberOfContractReview = x.SubscriptionServices.Select(x => x.NumberOfContractReview).FirstOrDefault(),
                    IsSubscriptionAlreadyPurchased = false,

                }).ToList();

                // now get current subscription plan details if user is already subscribed to any subscription
                if (!string.IsNullOrEmpty(userId))
                {
                    // get user current subscription details
                    var userCurrentSubscriptionData = _lCContext.UserSubscriptionDetails.Include(x => x.Subscription).Where(x => x.UserId == userId && x.SubscriptionStatus == (short)Status.Active).FirstOrDefault();
                    if (userCurrentSubscriptionData != null)
                    {
                        response.Data.CurrentUserSubscriptionPlanName = userCurrentSubscriptionData.Subscription.SubscriptionName;
                        foreach (var item in subscriptionDataList)
                        {
                            if (userCurrentSubscriptionData.SubscriptionId == item.SubscriptionId)
                            {
                                item.IsSubscriptionAlreadyPurchased = true;
                            }
                        }
                    }
                }
                response.Data.subscriptionDataModelList = subscriptionDataList;
                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// Update database on user subscription created
        /// </summary>
        public ResponseData<bool> UpdateDataBaseOnUserSubscriptionCreated(string stripeCustomerId, string stripeSubscriptionId, string priceId, Dictionary<string, string> meta)
        {
            var response = new ResponseData<bool>();
            try
            {
                decimal discount = 0;
                var promoCode = "";
                var strDiscount = "0";
                if (meta != null && meta.Any())
                {
                    if (meta.ContainsKey("SubscriptionPromoCode"))
                    {
                        meta.TryGetValue("SubscriptionPromoCode", out promoCode);
                    }
                    if (meta.ContainsKey("SubscriptionDiscountPrice"))
                    {
                        meta.TryGetValue("SubscriptionDiscountPrice", out strDiscount);
                    }
                    decimal.TryParse(strDiscount, out discount);
                }

                var userData = _lCContext.AspNetUsers.Where(x => x.StripeCustomerId == stripeCustomerId)
                               .Select(x => new
                               {
                                   UserId = x.Id,
                                   Email = x.Email,
                                   FirstName = x.FirstName,
                                   LastName = x.LastName
                               }).FirstOrDefault();

                var subscriptionData = _lCContext.Subscription.Where(x => x.PriceId == priceId)
                    .Select(x => new
                    {
                        SubscriptionId = x.Id,
                        SubscriptionName = x.SubscriptionName,
                        Price = x.Amount
                    }).FirstOrDefault();
                var userSubscriptionData = new UserSubscriptionDetails()
                {
                    Id = Guid.NewGuid().ToString(),
                    SubscriptionId = subscriptionData.SubscriptionId,
                    UserId = userData.UserId,
                    StripeUserSubscribeId = stripeSubscriptionId,
                    CreatedBy = userData.UserId,
                    CreatedOn = DateTime.UtcNow,
                    UpdatedBy = userData.UserId,
                    UpdatedOn = DateTime.UtcNow,
                    SubscriptionStatus = (short)Status.Active,
                    SubscriptionStartDate = DateTime.UtcNow,
                    DiscountPrice = discount,
                    PromoCode = promoCode
                };
                _lCContext.UserSubscriptionDetails.Add(userSubscriptionData);
                _lCContext.SaveChanges();
                response.Status = true;
                response.Data = true;
                // send user subscription purchase mail 
                if (response.Status)
                {
                    _workFlowEmailUserService.SendUserSubscriptionPurchaseMail(userData.Email, userData.FirstName + " " + userData.LastName, subscriptionData.SubscriptionName, subscriptionData.Price, discount,promoCode);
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
        /// Update database on user subscription created
        /// </summary>
        public ResponseData<bool> UpdateDatabaseIfSubscriptionCancelDueToStripeOrByUser(string stripeCustomerId, string stripeSubscriptionId)
        {
            var response = new ResponseData<bool>();
            try
            {
                var userData = _lCContext.AspNetUsers.Where(x => x.StripeCustomerId == stripeCustomerId)
                              .Select(x => new
                              {
                                  UserId = x.Id,
                                  Email = x.Email,
                                  FirstName = x.FirstName,
                                  LastName = x.LastName
                              }).FirstOrDefault();

                var subscriptionData = _lCContext.UserSubscriptionDetails.Include(x => x.Subscription).Where(x => x.StripeUserSubscribeId == stripeSubscriptionId).FirstOrDefault();
                // subscription cancelled successfully. now update the user subscription detail table
                subscriptionData.SubscriptionStatus = (short)Status.Cancelled;
                subscriptionData.UpdatedOn = DateTime.UtcNow;
                subscriptionData.UpdatedBy = userData.Email;
                subscriptionData.SubscriptionEndDate = DateTime.UtcNow;
                _lCContext.Update(subscriptionData);
                _lCContext.SaveChanges();
                response.Data = true;
                response.Status = true;
                // if response true send user subscription cancel email
                if (response.Status)
                {
                    _workFlowEmailUserService.SendUserSubscriptionCancelAcknowledgementMail(userData.Email, userData.FirstName + " " + userData.LastName, subscriptionData.Subscription.SubscriptionName);
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResponseData<bool> CancelIncompleteSubscriptionSubscription(string stripeSubscriptionId)
        {
            var response = new ResponseData<bool>();
            try
            {
                var data = _stripePaymentService.CancelUserSubsriptionFromStripIfPaymentFailedOrIncomplete(stripeSubscriptionId);
                if (data.Status)
                {
                    response.Data = true;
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

        #endregion
    }
}
