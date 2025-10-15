using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;
using System.Collections.Generic;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin  User Form/Template Service Detail Interface
    /// </summary>
    public interface IUserFormTemplateDetailService
    {
        /// <summary>
        /// Gets the template purchase service list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<UserTemplatePurchaseDataModel>> GetList(DTParameters dtParam);

        /// <summary>
        /// Gets the form purchase service list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<UserFormPurchaseDataListModel>> GetFormPurchaseList(DTParameters dtParam);

        ResponseData<List<FormApplicationDataListModel>> GetBusinessFormationList(string userId, string userServicePurchaseId);

        ResponseData<List<FormApplicationDataListModel>> GetUserCorporationList(string userId, string userServicePurchaseId);

        ResponseData<List<FormApplicationDataListModel>> GetUserCopyRegistrationList(string userId, string userServicePurchaseId);

        ResponseData<List<FormApplicationDataListModel>> GetUserTradeMarkList(string userId, string userServicePurchaseId);

        ResponseData<AdminUserBusinessFormationDataModel> GetBusinessFormationUserDetail(string id);

        ResponseData<CorporationFormationDetailModel> GetCorporationFormationUserDetail(string id);
        ResponseData<CopyRightRegistrationDetailModel> GetCopyRightRegisterUserDetail(string id);
        ResponseData<TradeMarkDetailModel> GetTradeMarkDetail(string id);
    }
}
