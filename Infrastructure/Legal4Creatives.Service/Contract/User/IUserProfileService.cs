using Evince.Utility;
using Legal4Creatives.Model.User;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Contract.User
{
    /// <summary>
    /// User Profile Service Interface
    /// </summary>
    public interface IUserProfileService
    {
        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        Task<ResponseData<UserProfileModel>> GetById(string id);

        /// <summary>
        /// Upsert user profile details.
        /// </summary>
        /// <returns></returns>
        ResponseData<bool> UpsertProfile(UserProfileModel model);

        /// <summary>
        /// Get User service details
        /// </summary>
        /// <returns></returns>
        ResponseData<UserMyServicesDetailModel> GetUserMyServicesDetails(string userId);
    }
}
