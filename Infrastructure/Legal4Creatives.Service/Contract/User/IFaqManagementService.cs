using Evince.Utility;
using Legal4Creatives.Model.User;
using System.Collections.Generic;

namespace Legal4Creatives.Service.Contract.User
{
    /// <summary>
    /// FAQ Management Service Interface
    /// </summary>
    public interface IFaqManagementService
    {
        /// <summary>
        /// Gets the faq management list.
        /// </summary>
        /// <returns></returns>
        ResponseData<List<FaqManagementModel>> GetList();

        /// <summary>
        /// Gets the faq management list load more.
        /// </summary>
        /// <returns></returns>
        ResponseData<List<FaqManagementModel>> LoadMoreFaqListData(int dataCount);
    }
}
