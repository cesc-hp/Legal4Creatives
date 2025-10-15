using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin  Service Interface
    /// </summary>
    public interface IAdminIndustryService
    {
        /// <summary>
        /// Gets the list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<AdminIndustryModel>> GetList(DTParameters dtParam);

        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminIndustryModel> GetById(string id);

        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<AdminIndustryModel> Upsert(AdminIndustryModel model);

        /// <summary>
        /// Gets the last display order.
        /// </summary>
        /// <returns></returns>
        ResponseData<int> GetLastDisplayOrder();

    }
}
