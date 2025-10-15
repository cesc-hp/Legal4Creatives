using Evince.Utility;
using Legal4Creatives.Model.User;

namespace Legal4Creatives.Service.Contract.User
{   /// <summary>
    /// User legal Service Interface
    /// </summary>
    public interface ILegalService
    {
        /// <summary>
        /// Gets the service details list
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<CarteServiceDetailModel> GetServiceDetailList(string userId);
    }
}
