using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Identity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;
using System.Security.Policy;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// User Registration service 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class UserRegistrationService : BaseService, IUserRegistrationService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        private readonly UserManager<ApplicationUser> _userManager;
        #endregion


        #region || *** CTOR *** ||
        public UserRegistrationService(LCContext lCContext, IHttpContextAccessor httpContextAccesor,
            UserManager<ApplicationUser> userManager) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
            _userManager = userManager;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public ResponseData<UserSignUpModel> Signup(UserSignUpModel model)
        {
            var response = new ResponseData<UserSignUpModel>();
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
                        // if new user created email confirmed will be false it will be confirmed by user
                        entity.EmailConfirmed = false;
                        entity.IsTermsAccepted = model.IsTermsAccepted;
                        entity.Status = (short)Status.InActive;
                        var result = _userManager.CreateAsync(entity, model.Password).Result;

                        if (result.Succeeded)
                        {
                            var user = _userManager.FindByEmailAsync(entity.Email).Result;
                            result = _userManager.AddToRoleAsync(user, model.Role).Result;
                            response.Status = true;
                            response.Message = Messages.Success;
                            response.Data = entity.ToType<UserSignUpModel>();
                        }
                        else
                        {
                            response.Status = false;
                            response.Message = string.Join(',', result.Errors.Select(x => x.Description));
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

        /// <summary>
        /// Update user account status to active if email confirmed
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public ResponseData<bool> ActivateUserAccount(string userId)
        {
            var response = new ResponseData<bool>();
            try
            {
                var user = _userManager.FindByIdAsync(userId).Result;
                if(user != null)
                {
                    user.Status = (short)Status.Active;
                    user.UpdatedBy = user.Email;
                    user.UpdatedOn = DateTime.UtcNow;
                }
                var result = _userManager.UpdateAsync(user).Result;
                if (result.Succeeded)
                {
                    response.Status = true;
                    response.Data = true;
                }
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Data = false;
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
