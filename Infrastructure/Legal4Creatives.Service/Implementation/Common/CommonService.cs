using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Common;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.Common;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Common
{
    /// <summary>
    /// Common Service Class
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public class CommonService : BaseService, ICommonService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion

        #region || *** CTOR *** ||
        public CommonService(LCContext lCContext, IHttpContextAccessor httpContextAccesor
           ) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||

        public ResponseDataList<string> autoLoadState(string stateName)
        {
            var response = new ResponseDataList<string>();
            try
            {
                var stateData = from states in _lCContext.State.ToList()
                                where states.StateName.ToLower().StartsWith(stateName.ToLower()) && states.CountryId == 1
                                select new { states.StateName };

                response.Data = stateData.Select(x => x.StateName);
                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        public ResponseDataList<string> autoLoadCity(string cityName, string stateName)
        {
            var response = new ResponseDataList<string>();
            try
            {
                var statId = _lCContext.State.Where(x => x.StateName == stateName).Select(x => x.StateId).FirstOrDefault();
                var cities = _lCContext.City.Where(x => x.StateId == statId).ToList();
                // optimized way search records only in filtered selected state list
                var citi = from citidata in cities
                           where citidata.CityName.ToLower().StartsWith(cityName.ToLower())
                           select new { citidata.CityName };

                // Not optimized - records are getting to slow
                //var cityData = from Cities in _lCContext.City.Include(x => x.State).ToList()
                //               where Cities.CityName.StartsWith(cityName) && Cities.State.StateName == stateName
                //               select new { Cities.CityName };

                response.Data = citi.Select(x => x.CityName);
                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        // use to check if state city is exist which is selected by user using auto complete
        public ResponseData<bool> IsStateCityExist(string state, string city)
        {
            var response = new ResponseData<bool>();
            try
            {
                var isStateExist = _lCContext.State.Any(x => x.StateName.ToLower() == state.ToLower());
                var isCityExist = _lCContext.City.Any(x => x.CityName.ToLower() == city.ToLower());
                if (isStateExist == false && isCityExist == false)
                {
                    response.Data = false;
                    response.Message = "State and City not exist";
                }
                else if (isCityExist == false)
                {
                    response.Data = false;
                    response.Message = StateCityErrorMessages.CityNotExist;
                }
                else if (isStateExist == false)
                {
                    response.Data = false;
                    response.Message = StateCityErrorMessages.StateNotExist;
                }
                else
                {
                    response.Data = true;
                }
            }
            catch (Exception ex)
            {
                response.Data = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResponseData<bool> IsCityBelongsToState(string stateName, string cityName)
        {
            var response = new ResponseData<bool>();
            try
            {
                var stateId = _lCContext.State.Where(x => x.StateName == stateName).Select(x => x.StateId).FirstOrDefault();
                var stateIdsAssociatedWithCity = _lCContext.City.Where(x => x.CityName == cityName).Select(x => x.StateId).ToList();

                // check state id in the list of state ids associate with city
                var isStateIdBelongsTotheCity = stateIdsAssociatedWithCity.Contains(stateId);

                if (isStateIdBelongsTotheCity == false)
                {
                    response.Data = false;
                    response.Message = "State and City Associte is incorrect please check again";
                }
                else
                {
                    response.Data = true;
                }
                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Data = false;
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// Get Subscription Servies Details
        /// /// </summary>
        public ResponseData<SubscriptionServicesModel> GetSubscriptionServices(string subscriptionId)
        {
            var response = new ResponseData<SubscriptionServicesModel>();
            try
            {
                var serviceData = _lCContext.SubscriptionServices.Include(x => x.Subscription).Where(x => x.SubscriptionId == subscriptionId).FirstOrDefault();
                if (serviceData != null)
                {
                    var entityModel = serviceData.ToType<SubscriptionServicesModel>();
                    entityModel.SubscriptionName = serviceData.Subscription.SubscriptionName;
                    response.Data = entityModel;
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

        public ResponseData<bool> UpdateSubscriptionServiceData(SubscriptionServicesModel model)
        {
            var response = new ResponseData<bool>();
            try
            {
                if (model != null)
                {
                    var serviceData = _lCContext.SubscriptionServices.Where(x => x.Id == model.Id).FirstOrDefault();
                    if (serviceData != null)
                    {
                        serviceData.NumberOfMins = model.NumberOfMins;
                        serviceData.NumberOfPhoneCalls = model.NumberOfPhoneCalls;
                        serviceData.NumberOfContractReview = model.NumberOfContractReview;
                        _lCContext.Update(serviceData);
                        _lCContext.SaveChanges();
                        response.Data = true;
                        response.Status = true;
                    }
                    else
                    {
                        response.Status = false;
                    }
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
        /// Get subscription list with detail
        /// /// </summary>
        public ResponseData<List<GetSubscriptionDetailListModel>> GetSubscriptionDetailList()
        {
            var response = new ResponseData<List<GetSubscriptionDetailListModel>>();
            try
            {
                var subscriptionList = _lCContext.Subscription.Include(x => x.SubscriptionServices).Where(x => x.Status == (short)Status.Active)
                    .OrderBy(x => x.DisplayOrder).AsQueryable();
                response.Data = subscriptionList.Select(x => new GetSubscriptionDetailListModel
                {
                    SubscriptionId = x.Id,
                    Amount = x.Amount,
                    SubsriptionName = x.SubscriptionName,
                    NumberOfMins = x.SubscriptionServices.Select(x => x.NumberOfMins).FirstOrDefault(),
                    NumberOfPhoneCalls = x.SubscriptionServices.Select(x => x.NumberOfPhoneCalls).FirstOrDefault(),
                    NumberOfContractReview = x.SubscriptionServices.Select(x => x.NumberOfContractReview).FirstOrDefault()
                }).ToList();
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
        /// Check if user has any active subscription or not
        /// /// </summary>
        public ResponseData<bool> IsUserHasAnyActiveSubscription(string userId)
        {
            var response = new ResponseData<bool>();
            try
            {
                response.Data = _lCContext.UserSubscriptionDetails
                                .Any(x => x.UserId == userId && x.SubscriptionStatus == (short)Status.Active);
                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResponseData<bool> IsUserHasAnyServicePurchased(string userId)
        {
            var response = new ResponseData<bool>();
            try
            {
                response.Data = _lCContext.UserServicePurchaseDetails
                    .Any(x => x.UserId == userId);
                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }
        public ResponseData<bool> CheckEmailExists(string email, string userId)
        {
            var response = new ResponseData<bool>();
            try
            {
                if (!string.IsNullOrEmpty(userId))
                {
                    var userMail = _lCContext.AspNetUsers.Where(x => x.Id == userId).Select(x => x.UserName).FirstOrDefault();
                    response.Data = _lCContext.AspNetUsers.Any(x => x.UserName.Equals(email) && x.Status != Convert.ToByte(Status.Deleted));
                    if (response.Data)
                    {
                        // is user is authenticated and it enter is pre existed email again then will stop the validation for exist
                        if (userMail == email)
                        {
                            response.Data = true;
                        }
                        else
                        {
                            response.Data = false;
                        }
                    }
                    else
                    {
                        response.Data = true;
                    }
                    response.Status = true;
                }
                else
                {
                    response.Data = _lCContext.AspNetUsers.Any(x => x.UserName.Equals(email) && x.Status != Convert.ToByte(Status.Deleted));
                    if (response.Data)
                    {
                        response.Data = false;
                    }
                    else
                    {
                        response.Data = true;
                    }
                    response.Status = true;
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
        /// Get subscription Description detail
        /// /// </summary>
        public ResponseData<GetServiceDescriptionModel> GetServiceDescription(string serviceId)
        {
            var response = new ResponseData<GetServiceDescriptionModel>();
            try
            {
                if (!string.IsNullOrEmpty(serviceId))
                {
                    var serviceData = _lCContext.Services.Where(x => x.Id == serviceId)
                                      .Select(x => new GetServiceDescriptionModel()
                                      {
                                          ServiceDescription = x.ServiceDescription,
                                          ServiceName = x.ServiceName
                                      }).FirstOrDefault();
                    if(serviceData != null)
                    {
                        response.Data = serviceData;
                        response.Status = true;
                    }
                    else
                    {
                        response.Status = false;
                    }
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
        /// Add Free Service to the User
        /// /// </summary>
        public ResponseData<bool> AddFreeServiceToUser(FreeServiceAddModel model)
        {
            var response = new ResponseData<bool>();
            try
            {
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
                response.Message = "Service Purchased Successfully";
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Check user service purchase status before form fill
        /// /// </summary>
        public ResponseData<bool> CheckUserServicePurchaseStatus(string userId, string userServicePurchaseId)
        {
            var respone = new ResponseData<bool>();
            try
            {
                var checkUser = _lCContext.UserServicePurchaseDetails.Where(x => x.UserId == userId && x.Id == userServicePurchaseId).Select(x => x.Status).FirstOrDefault();
                if(checkUser == (short)Status.Active)
                {
                    respone.Data = true;
                    respone.Status = true;
                    respone.Message = "Success";
                }
                else
                {
                    respone.Data = false;
                    respone.Status = false;
                    respone.Message = "Fail";
                }
            }
            catch (Exception ex)
            {
                respone.Status = false;
                respone.Message = ex.Message;
            }
            return respone;
        }

        public ResponseData<List<CarteServiceDataModel>> GetServiceDetailList(List<string> serviceIds)
        {
            var response = new ResponseData<List<CarteServiceDataModel>>();
            var serviceDataList = (from a in _lCContext.Services.AsEnumerable()
                      where serviceIds.Any(c => c.Contains(a.Id))
                      select a).ToList();

            var data = serviceDataList.ToType<List<CarteServiceDataModel>>();
            response.Data = new List<CarteServiceDataModel>();
            response.Data = data;
            response.Status = true;
            return response;
        }
        #endregion
    }
}
