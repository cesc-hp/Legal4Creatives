using Evince.Utility;
using Legal4Creatives.Model.User;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Contract.User
{
    /// <summary>
    /// Contact us Service Interface
    /// </summary>
    public interface IContactUsService
    {
        /// <summary>
        /// Send Contact Us Mail to the admin of legal 4 creatives.
        /// </summary>
        /// <returns></returns>
        Task<ResponseData<bool>> SendContactUsMail(ContactUsModel model);

        /// <summary>
        /// subscribe news letter to user
        /// </summary>
        /// <returns></returns>
        ResponseData<bool> AddNewsLetter(string email);


        /// <summary>
        /// Sends newsletter subscription mail
        /// </summary>
        /// <param name="email">The email.</param>
        Task<ResponseData<bool>> SendNewsLetterSubscriptionMail(string email);
    }
}
