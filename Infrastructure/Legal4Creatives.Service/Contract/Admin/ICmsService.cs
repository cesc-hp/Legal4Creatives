using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin CMS Service Interface
    /// </summary>

    public interface ICmsService
    {
        /// <summary>
        /// Gets the list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<AdminCmsModel>> GetList(DTParameters dtParam);

        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminCmsModel> GetById(string id);

        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<AdminCmsModel> Upsert(AdminCmsModel model);
    }
}
