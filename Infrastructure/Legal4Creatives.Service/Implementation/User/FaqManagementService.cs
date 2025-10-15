using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// Faq management service 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class FaqManagementService : BaseService, IFaqManagementService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;

        #endregion

        #region || *** CTOR *** ||
        public FaqManagementService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Gets the faq management list.
        /// </summary>
        /// <returns></returns>
        public ResponseData<List<FaqManagementModel>> GetList()
        {
            var response = new ResponseData<List<FaqManagementModel>>();
            try
            {
                // fetch faq management list to by default take only 8 records using Linq Take
                var data = _lCContext.Faq.Where(x => x.Status == Convert.ToByte(Status.Active))
                           .OrderBy(x => x.DisplayOrder).ToList();
                var faqDataList = data.ToType<List<FaqManagementModel>>();
                response.Data = faqDataList;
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
        /// Gets the faq management list load more.
        /// </summary>
        /// <returns></returns>
        public ResponseData<List<FaqManagementModel>> LoadMoreFaqListData(int dataCount)
        {
            var response = new ResponseData<List<FaqManagementModel>>();
            try
            {
                // fetch faq management list to by default take only 8 records using Linq Take
                var data = _lCContext.Faq.Where(x => x.Status == Convert.ToByte(Status.Active))
                           .OrderBy(x => x.DisplayOrder).Skip(dataCount).Take(8).ToList();
                var faqDataList = data.ToType<List<FaqManagementModel>>();
                response.Data = faqDataList;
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
