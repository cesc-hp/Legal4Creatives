using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Helper;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Admin User Service Interface
    /// </summary>

    public interface IUserService
    {
        /// <summary>
        /// Gets the list.
        /// </summary>
        /// <param name="dtParam">The dt parameter.</param>
        /// <returns></returns>
        ResponseData<DataTableList<UserListModel>> GetList(DTParameters dtParam);

        /// <summary>
        /// Gets the by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseData<AdminUserModel> GetById(string id);

        /// <summary>
        /// Upserts the specified model.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<AdminUserModel> Upsert(AdminUserModel model);

        /// <summary>
        /// Removes the profile photo.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        ResponseStatus RemoveProfilePhoto(string id);

        /// <summary>
        /// Deletes the specified identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="actionBy">The action by.</param>
        /// <param name="isHardDelete">if set to <c>true</c> [is hard delete].</param>
        /// <returns></returns>
        ResponseStatus Delete(string id);
    }
}
