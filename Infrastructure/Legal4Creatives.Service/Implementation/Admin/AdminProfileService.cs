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
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Implementation.Admin
{

    /// <summary>
    /// Admin User Service Class
    /// </summary>
    /// Created By:- Pranjal Chaudari
    public class AdminProfileService : BaseService, IAdminProfileService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        private readonly UserManager<ApplicationUser> _userManager;
        #endregion

        #region || *** CTOR *** ||
        public AdminProfileService(LCContext lCContext, IHttpContextAccessor httpContextAccesor,
            UserManager<ApplicationUser> userManager) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
            _userManager = userManager;
        }
        #endregion


        #region || *** Methods *** ||
        public async Task<ResponseData<AdminUserModel>> GetById(string id)
        {
            var responseData = new ResponseData<AdminUserModel>();
            try
            {
                var user = await _userManager.FindByIdAsync(id);
                if(user != null)
                {
                    var userModel = user.ToType<AdminUserModel>();
                    responseData.Data = userModel;
                    responseData.Status = true;
                    responseData.Message = Messages.Success;
                }
            }
            catch (Exception ex)
            {
                responseData.Status = false;
                responseData.Message = ex.Message;
            }
            return responseData;
        }

        public async Task<ResponseStatus> RemoveProfilePhoto(string id)
        {
            var response = new ResponseStatus();
            try
            {
                var userData = await _lCContext.AspNetUsers.Where(x => x.Id == id).FirstOrDefaultAsync();
                if (userData != null)
                {
                    userData.ProfileImage = null;
                    userData.UpdatedOn = DateTime.UtcNow;
                    _lCContext.Update(userData);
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

        public async Task<ResponseStatus> UpsertAdminUserProfile(AdminUserModel model)
        {
            var response = new ResponseStatus();
            try
            {
                var user = await _lCContext.AspNetUsers.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                if (user != null)
                {
                    user.ProfileImage = model.ProfileImage;
                    user.FirstName = model.FirstName;
                    user.LastName = model.LastName;
                    user.UpdatedOn = DateTime.UtcNow;
                    user.UpdatedBy = model.Id;
                    await _lCContext.SaveChangesAsync();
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
        #endregion
    }
}
