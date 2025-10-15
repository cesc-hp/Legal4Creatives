using System.Collections.Generic;
using System.Threading.Tasks;

namespace Evince.EmailSender
{
    /// <summary>
    /// Email Service Interface
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="fromEmail">From email.</param>
        /// <param name="fromName">From name.</param>
        /// <param name="toEmail">To email.</param>
        /// <param name="toName">To name.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="message">The message.</param>
        /// <returns></returns>
        Task SendAsync(string fromEmail, string fromName, string toEmail, string toName, string subject, string message);
        
        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="fromEmail">From email.</param>
        /// <param name="fromName">From name.</param>
        /// <param name="toEmail">To email.</param>
        /// <param name="toName">To name.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="message">The message.</param>
        /// <param name="attachments">The attachments.</param>
        /// <returns></returns>
        Task SendAsync(string fromEmail, string fromName, string toEmail, string toName, string subject, string message, Dictionary<string, string> attachments);
        
        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="fromEmail">From email.</param>
        /// <param name="fromName">From name.</param>
        /// <param name="toEmail">To email.</param>
        /// <param name="toName">To name.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="message">The message.</param>
        /// <param name="attachments">The attachments.</param>
        /// <param name="bccName">Name of the BCC.</param>
        /// <param name="bccEmail">The BCC email.</param>
        /// <returns></returns>
        Task SendAsync(string fromEmail, string fromName, string toEmail, string toName, string subject, string message, Dictionary<string, string> attachments, string bccName, string bccEmail);
    }
}
