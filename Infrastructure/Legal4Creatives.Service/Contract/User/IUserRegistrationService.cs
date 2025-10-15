using Evince.Utility;
using Legal4Creatives.Model.User;

namespace Legal4Creatives.Service.Contract.User
{
    public interface IUserRegistrationService
    {
        /// <summary>
        /// Insert the specified model and register the user.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<UserSignUpModel> Signup(UserSignUpModel model);


        /// <summary>
        /// Update user account status to active if email confirmed
        /// </summary>
        /// <param name="model">The model.</param>
        /// <returns></returns>
        ResponseData<bool> ActivateUserAccount(string userId);

    }
}
