using Evince.Utility;
using Legal4Creatives.Model.User;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Contract.User
{
    /// <summary>
    /// User Form Service interface
    /// </summary>
    public interface IUserFormService
    {
        /// <summary>
        /// Submit user business formation LLC Form
        /// </summary>
        /// <returns></returns>
        ResponseData<bool> BusinessFormationFormSubmit(BusinessFormationModel model);

        /// <summary>
        /// Submit user corporation form
        /// </summary>
        /// <returns></returns>
        ResponseData<bool> CorporationFormSubmit(CorporationModel model);


        /// <summary>
        /// Submit user copy right registration application form
        /// </summary>
        /// <returns></returns>
        Task<ResponseData<bool>> CopyRightRegistrationApplicationSubmit(CopyRightRegistrationModel model);

        /// <summary>
        /// Submit user trade mark registration application form
        /// </summary>
        /// <returns></returns>
        Task<ResponseData<bool>> TradeMarkRegistrationFormSubmit(TradeMarkModel model);
    }
}
