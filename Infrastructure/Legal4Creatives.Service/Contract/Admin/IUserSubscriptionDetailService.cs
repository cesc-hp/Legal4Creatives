using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin User Subscription Detail Service Interface
    /// </summary>
    public interface IUserSubscriptionDetailService
    {
        /// <summary>
        /// Gets the subscription list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<AdminUserSubscriptionDetailModel>> GetList(DTParameters dtParam);

        /// <summary>
        /// Get Email Template by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminUserSubscriptionDetailModel> GetById(string id);

    }
}
