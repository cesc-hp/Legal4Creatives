using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Identity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.Common;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// User Profile service 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class UserProfileService : BaseService, IUserProfileService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICommonService _commonService;
        #endregion

        #region || *** CTOR *** ||
        public UserProfileService(LCContext lCContext, IHttpContextAccessor httpContextAccesor,
            UserManager<ApplicationUser> userManager, ICommonService commonService) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
            _userManager = userManager;
            _commonService = commonService;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public async Task<ResponseData<UserProfileModel>> GetById(string id)
        {
            var response = new ResponseData<UserProfileModel>();
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                var entity = user.ToType<UserProfileModel>();

                entity.IsUserSubscribed = _commonService.IsUserHasAnyActiveSubscription(id).Data;
                entity.IsUserHasAnyServicePurchased = _commonService.IsUserHasAnyServicePurchased(id).Data;
                response.Data = entity;
                response.Status = true;
                response.Message = Messages.Success;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Get User service details
        /// </summary>
        /// <returns></returns>
        public ResponseData<UserMyServicesDetailModel> GetUserMyServicesDetails(string userId)
        {
            var response = new ResponseData<UserMyServicesDetailModel>();
            response.Data = new UserMyServicesDetailModel();
            try
            {
                var userServices = _lCContext.UserServicePurchaseDetails.Include(x => x.Service)
                                   .Where(x => x.UserId == userId)
                                   .Select(x => new UserMyServiceDetailDataModel()
                                   {
                                       UserServicePurchaseId = x.Id,
                                       ServiceId = x.ServiceId,
                                       ServiceName = x.Service.ServiceName,
                                       IsFormBasedService = Convert.ToBoolean(x.Service.IsFormBasedService),
                                       IsTemplateBasedService = Convert.ToBoolean(x.Service.IsTemplateBasedService),
                                       FormMethodName = x.Service.FormMethodName,
                                       TemplatePath = x.Service.TemplatePath,
                                       ReadThisPath = x.Service.ReadThisDocumentPath,
                                       IsCallSchedulingEnableForService = Convert.ToBoolean(x.Service.IsCallSchedulingEnableForService)
                                   }).ToList();
                response.Data.userMyServiceDetailsList = userServices;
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
        /// Upsert user profile details.
        /// </summary>
        /// <returns></returns>
        public ResponseData<bool> UpsertProfile(UserProfileModel model)
        {
            var response = new ResponseData<bool>();
            try
            {
                // set default Role to be User
                model.Role = Legal4CreativesRoles.User;
                if (!IsUserExist(model.Email, model.Id).Status)
                {
                    SetBaseValue(model, model.Id);

                    // Convert model to entity object
                    var entity = model.ToType<ApplicationUser>();

                    entity.NormalizedEmail = entity.Email.ToUpper();
                    entity.UserName = entity.Email;
                    entity.NormalizedUserName = entity.UserName.ToUpper();
                    if (entity != null)
                    {
                        //update
                        if (!string.IsNullOrEmpty(model.Id))
                        {
                            var user = _userManager.FindByIdAsync(model.Id).Result;
                            if (user != null)
                            {
                                user.FirstName = entity.FirstName;
                                user.LastName = entity.LastName;
                                user.PhoneNumber = entity.PhoneNumber;
                                user.ProfileImage = entity.ProfileImage;
                                user.Country = entity.Country;
                                user.State = entity.State;
                                user.City = entity.City;
                                user.Address = entity.Address;
                                user.Profession = entity.Profession;
                                user.CompanyName = entity.CompanyName;
                                user.CompanyEmail = entity.CompanyEmail;
                                user.CompanyAddress = entity.CompanyAddress;
                                user.Industry = entity.Industry;
                                user.Email = entity.Email;
                                user.NormalizedEmail = entity.NormalizedEmail;
                                user.UserName = entity.Email;
                                user.NormalizedUserName = entity.UserName.ToUpper();
                            }
                            if (model.Password != null)
                            {
                                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, model.Password);
                            }
                            var result = _userManager.UpdateAsync(user).Result;
                            if (result.Succeeded)
                            {
                                if (model.Role != null)
                                {
                                    _ = _userManager.RemoveFromRolesAsync(user, _userManager.GetRolesAsync(user).Result).Result;
                                    result = _userManager.AddToRoleAsync(user, model.Role).Result;
                                }
                                response.Status = true;
                                response.Message = Messages.Success;
                                response.Data = true;
                            }
                            else
                            {
                                response.Status = false;
                                response.Message = string.Join(',', result.Errors.Select(x => x.Description));
                            }
                        }
                    }
                    else
                    {
                        response.Status = false;
                        response.Message = Messages.Error;
                    }
                }
                else
                {
                    response.Status = false;
                    response.Message = string.Format(Messages.AlreadyExist, model.Email);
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

        #region || *** Private Methods *** ||
        /// <summary>
        /// Determines whether [is user exist] [the specified user name].
        /// </summary>
        /// <param name="userName">Name of the user.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        private ResponseStatus IsUserExist(string userName, string userId)
        {
            var response = new ResponseStatus();
            try
            {
                if (!string.IsNullOrEmpty(userId))
                {
                    response.Status = _lCContext.AspNetUsers.Any(x => x.UserName.Equals(userName) && x.Id != userId && x.Status != Convert.ToByte(Status.Deleted));
                    response.Message = response.Status ? Messages.Success : Messages.Error;
                }
                else
                {
                    response.Status = _lCContext.AspNetUsers.Any(x => x.UserName.Equals(userName) && x.Status != Convert.ToByte(Status.Deleted));
                    response.Message = response.Status ? Messages.Success : Messages.Error;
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
