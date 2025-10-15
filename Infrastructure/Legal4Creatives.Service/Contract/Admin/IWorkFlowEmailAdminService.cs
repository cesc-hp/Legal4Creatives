using System.Threading.Tasks;

namespace Legal4Creatives.Service.Contract.Admin
{
    public interface IWorkFlowEmailAdminService
    {
        /// <summary>
        /// Sends the mail forgot password.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="username">The username.</param>
        /// <param name="forgotPasswordUrl">The forgot password URL.</param>
        Task SendMailForgotPassword(string email, string username, string forgotPasswordUrl);
    }
}
