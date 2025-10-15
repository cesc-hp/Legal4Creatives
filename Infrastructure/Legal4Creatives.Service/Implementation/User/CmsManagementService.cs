using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// CMS management service 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class CmsManagementService: BaseService, ICmsManagementService
    {

        #region || *** Private Variable *** ||
        private readonly LCContext _lCContext;
        #endregion


        #region || *** CTOR *** ||
        public CmsManagementService(LCContext lCContext, IHttpContextAccessor httpContextAccesor):base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion


        #region || *** Methods *** ||
        /// <summary>
        /// Get CMS by Key identifier.
        /// </summary>
        /// <param name="key">The identifier.</param>
        /// <returns>CMS Details</returns>
        public ResponseData<CmsModel> GetByKey(string key)
        {
            var response = new ResponseData<CmsModel>();
            try
            {
                var cmsData = _lCContext.Cms.Where(x => x.Key == key).FirstOrDefault();
                var entity = cmsData.ToType<CmsModel>();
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
        #endregion
    }
}
