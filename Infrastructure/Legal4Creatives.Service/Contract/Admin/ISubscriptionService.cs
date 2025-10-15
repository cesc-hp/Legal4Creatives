using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin Subscription Service Interface
    /// </summary>
    public interface ISubscriptionService
    {
        /// <summary>
        /// Gets the subscription list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<AdminSubscriptionModel>> GetList(DTParameters dtParam);
       
        /// <summary>
        /// Get Email Template by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminSubscriptionModel> GetById(string id);

        /// <summary>
        /// Update the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<bool> Update(AdminSubscriptionModel model);
    }
}
