using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Model.Identity;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.Admin
{
    /// <summary>
    /// User Service Class
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public class UserService : BaseService, IUserService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        private readonly UserManager<ApplicationUser> _userManager;
        #endregion


        #region || *** CTOR *** ||
        public UserService(LCContext lCContext, IHttpContextAccessor httpContextAccesor,
            UserManager<ApplicationUser> userManager) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
            _userManager = userManager;
        }
        #endregion


        #region || *** Methods *** ||

        /// <summary>
        /// Gets the list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        public ResponseData<DataTableList<UserListModel>> GetList(DTParameters dtParam)
        {
            var response = new ResponseData<DataTableList<UserListModel>>();
            try
            {
                var userData = _lCContext.AspNetUsers.Where(x => x.Status != (sbyte)Status.Deleted).AsQueryable();
                if (dtParam.Search != null)
                {
                    var sbFirstNameKey = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserListModel.FirstName))?.Search?.Value;
                    var sbLastNameKey = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserListModel.LastName))?.Search?.Value;
                    var sbEmailKey = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserListModel.Email))?.Search?.Value;
                    var sbStatus = dtParam.Columns.FirstOrDefault(x => x.Name == nameof(UserListModel.Status))?.Search?.Value;

                    if (!string.IsNullOrEmpty(sbFirstNameKey))
                    {
                        userData = userData.Where(r => r.FirstName.Contains(sbFirstNameKey.Trim()));
                    }

                    if (!string.IsNullOrEmpty(sbLastNameKey))
                    {
                        userData = userData.Where(r => r.LastName.Contains(sbLastNameKey.Trim()));
                    }
                    if (!string.IsNullOrEmpty(sbEmailKey))
                    {
                        userData = userData.Where(r => r.Email.Contains(sbEmailKey.Trim()));
                    }

                    if (!string.IsNullOrEmpty(sbStatus))
                    {
                        userData = userData.Where(r => r.Status == Convert.ToInt32(sbStatus));
                    }
                }


                var querySelector = userData.Select(x => new UserListModel
                {
                    Id = x.Id,
                    FirstName = x.FirstName,
                    LastName = x.LastName,
                    Email = x.Email,
                    Role = x.AspNetUserRoles.Select(y => y.Role.Name).FirstOrDefault(),
                    Status = x.Status
                });

                // get only user's data 
                querySelector = querySelector.Where(x => x.Role == Legal4CreativesRoles.User);

                querySelector = FieldSortingUtility.EntitySortByDatatableParam(querySelector, dtParam, FieldSortingUtility.UserFieldSort);

                var result = querySelector.GetPaged(dtParam.PageIndex == 0 ? 1 : dtParam.PageIndex + 1, dtParam.Length);

                response.Data = new DataTableList<UserListModel>()
                {
                    draw = dtParam.Draw,
                    recordsFiltered = result.RowCount,
                    recordsTotal = result.RowCount,
                    data = result.Results.AsEnumerable()
                };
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
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public ResponseData<AdminUserModel> GetById(string id)
        {
            var response = new ResponseData<AdminUserModel>();
            try
            {
                var user = _userManager.FindByIdAsync(id).Result;
                var entity = user.ToType<AdminUserModel>();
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
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        public ResponseData<AdminUserModel> Upsert(AdminUserModel model)
        {
            var response = new ResponseData<AdminUserModel>();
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
                                user.Status = entity.Status;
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
                                user.IsTermsAccepted = entity.IsTermsAccepted;
                                user.Email = entity.Email;
                                user.NormalizedEmail = entity.NormalizedEmail;
                                user.UserName = entity.UserName;
                                user.NormalizedUserName = entity.NormalizedUserName;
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
                                response.Data = entity.ToType<AdminUserModel>();
                            }
                            else
                            {
                                response.Status = false;
                                response.Message = string.Join(',', result.Errors.Select(x => x.Description));
                            }
                        }
                        else//insert
                        {
                            // if new user created from admin side then it has by default Email Confirmed
                            entity.EmailConfirmed = true;
                            var result = _userManager.CreateAsync(entity, model.Password).Result;

                            if (result.Succeeded)
                            {
                                var user = _userManager.FindByEmailAsync(entity.Email).Result;
                                result = _userManager.AddToRoleAsync(user, model.Role).Result;
                                response.Status = true;
                                response.Message = Messages.Success;
                                response.Data = entity.ToType<AdminUserModel>();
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

        /// <summary>
        /// Removes the profile photo.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public ResponseStatus RemoveProfilePhoto(string id)
        {
            ResponseStatus response = new ResponseStatus();
            try
            {
                var user = _lCContext.AspNetUsers.Where(x => x.Id == id).FirstOrDefault();
                if (user != null)
                {
                    user.ProfileImage = null;
                    user.UpdatedOn = DateTime.UtcNow;
                    user.UpdatedBy = id;
                    _lCContext.Update(user);
                    _lCContext.SaveChanges();
                    response.Status = true;
                    response.Message = Messages.Success;
                }
                else
                {
                    response.Status = false;
                    response.Message = Messages.Error;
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
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="actionBy">The action by.</param>
        /// <param name="isHardDelete">if set to <c>true</c> [is hard delete].</param>
        /// <returns></returns>
        public ResponseStatus Delete(string id)
        {
            ResponseStatus response = new ResponseStatus();
            try
            {
                var user = _lCContext.AspNetUsers.First(x => x.Id == id);
                if (user != null)
                {
                    // soft delete user, update status to InActive
                    user.Status = (short)Status.Deleted;
                    user.UpdatedBy = id;
                    user.UpdatedOn = DateTime.UtcNow;
                    _lCContext.SaveChanges();
                }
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
