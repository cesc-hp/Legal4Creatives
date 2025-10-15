using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin Faq Service Interface
    /// </summary>
   public interface INewsLetterService
    {
        /// <summary>
        /// Gets the faq list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<AdminNewsLetterModel>> GetList(DTParameters dtParam);


    }
}
