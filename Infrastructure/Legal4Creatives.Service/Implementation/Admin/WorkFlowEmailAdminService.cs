using Evince.EmailSender;
using Evince.Utility;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Implementation.Admin
{
    /// <summary>
    /// Workflow Service Admin
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class WorkFlowEmailAdminService : IWorkFlowEmailAdminService
    {
        #region || *** Private Variables *** ||
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly EmailSettings _emailSettingOptions;
        private readonly IEmailService _emailSender;
        private readonly AppSettings _appSettings;
        #endregion

        #region || *** CTOR *** ||
        public WorkFlowEmailAdminService(IWebHostEnvironment hostingEnvironment, IEmailService emailSender,
            IOptions<EmailSettings> emailSettingOptions, IOptions<AppSettings> appSettings)
        {
            _hostingEnvironment = hostingEnvironment;
            _emailSender = emailSender;
            _emailSettingOptions = emailSettingOptions.Value;
            _appSettings = appSettings.Value;
        }
        #endregion


        #region || *** METHODS *** ||

        /// <summary>
        /// Sends the mail forgot password.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="username">The username.</param>
        /// <param name="forgotPasswordUrl">The forgot password URL.</param>

        public async Task SendMailForgotPassword(string email, string username, string forgotPasswordUrl)
        {
            string webRootPath = _hostingEnvironment.WebRootPath;
            string filepath = webRootPath + EmailDetails.EmailTemplateForgotPassword;

            if (File.Exists(filepath))
            {
                StreamReader sr = new StreamReader(filepath);
                string forgotPasswordTemplate = sr.ReadToEnd();
                sr.Close();

                forgotPasswordTemplate = forgotPasswordTemplate.Replace("##USERNAME##", username);
                forgotPasswordTemplate = forgotPasswordTemplate.Replace("##FORGOTPASSWORDLINK##", forgotPasswordUrl);
                forgotPasswordTemplate = forgotPasswordTemplate.Replace("##COPYRIGHTYEAR##", DateTime.UtcNow.ToLocal().Year.ToString());
                forgotPasswordTemplate = forgotPasswordTemplate.Replace("##FACEBOOKURL##", _appSettings.FacebookUrl);
                forgotPasswordTemplate = forgotPasswordTemplate.Replace("##TWITTERURL##", _appSettings.TwitterUrl);
                forgotPasswordTemplate = forgotPasswordTemplate.Replace("##INSTAGRAMURL##", _appSettings.InstagramUrl);
                forgotPasswordTemplate = forgotPasswordTemplate.Replace("##LINKEDINURL##", _appSettings.LinkedinUrl);
                forgotPasswordTemplate = forgotPasswordTemplate.Replace("##SITEURL##", _appSettings.SiteURL);
                if (!string.IsNullOrWhiteSpace(email))
                {
                    var smtpOptions = _emailSettingOptions.SmtpOptions;
                    await _emailSender.SendAsync(smtpOptions.FromEmail, smtpOptions.UserName, email, username, EmailDetails.SubjectForForgotPassword, forgotPasswordTemplate, null, _emailSettingOptions.SmtpOptions.BccName, _emailSettingOptions.SmtpOptions.BccEmail);
                }
            }
        }
        #endregion

        #region || *** Private Methods *** ||

        // Master template Static header footer links settings
        private string SetAppSettings(string content)
        {
            content = content.Replace("##FACEBOOKURL##", _appSettings.FacebookUrl);
            content = content.Replace("##TWITTERURL##", _appSettings.TwitterUrl);
            content = content.Replace("##INSTAGRAMURL##", _appSettings.InstagramUrl);
            content = content.Replace("##LINKEDINURL##", _appSettings.LinkedinUrl);
            content = content.Replace("##YOUTUBE##", _appSettings.YoutubeUrl);
            content = content.Replace("##SITEURL##", _appSettings.SiteURL);
            return content;
        }
        #endregion
    }
}
