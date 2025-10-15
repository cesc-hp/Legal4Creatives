using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin  Service Interface
    /// </summary>
    public interface IAdminService
    {
        /// <summary>
        /// Gets the service list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<AdminServiceModel>> GetList(DTParameters dtParam);

        List<SelectListItem> GetIndustriesList();

        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<AdminServiceModel> Upsert(AdminServiceModel model);

        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminServiceModel> GetById(string id);

    }
}
