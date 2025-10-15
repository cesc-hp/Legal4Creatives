using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin Email Template Service Interface
    /// </summary>

    public interface IEmailTemplateService
    {
        /// <summary>
        /// Gets the list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<AdminEmailTemplateModel>> GetList(DTParameters dtParam);

        /// <summary>
        /// Get Email Template by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminEmailTemplateModel> GetById(string id);

        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<AdminEmailTemplateModel> Upsert(AdminEmailTemplateModel model);

        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<AdminEmailTemplateModel> GetByKey(string key);

    }
}
