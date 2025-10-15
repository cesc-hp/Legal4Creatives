using Evince.Utility;
using Legal4Creatives.Model.Admin;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin Profile Service Interface
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    public interface IAdminProfileService
    {
        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        Task<ResponseData<AdminUserModel>> GetById(string id);

        /// <summary>
        /// Removes the profile photo.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        Task<ResponseStatus> RemoveProfilePhoto(string id);

        /// <summary>
        /// Updates the admin user profile.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        Task<ResponseStatus> UpsertAdminUserProfile(AdminUserModel model);
    }
}
