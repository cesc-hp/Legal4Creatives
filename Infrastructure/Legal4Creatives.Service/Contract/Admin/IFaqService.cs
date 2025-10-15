using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin Faq Service Interface
    /// </summary>
    public interface IFaqService
    {
        /// <summary>
        /// Gets the faq list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<AdminFaqModel>> GetList(DTParameters dtParam);

        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminFaqModel> GetById(string id);

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminFaqModel> Delete(string id);

        /// <summary>
        /// Gets the last display order.
        /// </summary>
        /// <returns></returns>
        ResponseData<int> GetLastDisplayOrder();

        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<AdminFaqModel> Upsert(AdminFaqModel model);


    }
}
