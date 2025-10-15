using Evince.EmailSender;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.User;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// Contact us service 
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class ContactUsService : BaseService, IContactUsService
    {
        #region || *** Private Variables *** ||
        private readonly IEmailService _emailSender;
        private readonly LCContext _lCContext;
        private readonly EmailSettings _emailSettingOptions;
        private readonly AppSettings _appSettings;
        #endregion

        #region || *** CTOR *** ||
        public ContactUsService(IEmailService emailSender, IHttpContextAccessor httpContextAccesor,
            LCContext lCContext, IOptions<EmailSettings> emailSettingOptions,
            IOptions<AppSettings> appSettings) : base(httpContextAccesor)
        {
            _emailSender = emailSender;
            _lCContext = lCContext;
            _emailSettingOptions = emailSettingOptions.Value;
            _appSettings = appSettings.Value;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Send Contact Us Mail to the admin of legal 4 creatives.
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseData<bool>> SendContactUsMail(ContactUsModel model)
        {
            var respone = new ResponseData<bool>();
            try
            {
                var mailTemplate = await _lCContext.EmailTemplate.FirstOrDefaultAsync(x => x.Key == EmailTemplateConstants.ContactUsTemplateKey);
                var mailTemplateBody = mailTemplate.Body;
                mailTemplateBody = mailTemplateBody.Replace("##Name##", model.Name);
                mailTemplateBody = mailTemplateBody.Replace("##Subject##", model.Subject);
                mailTemplateBody = mailTemplateBody.Replace("##PhoneNumber##", model.PhoneNumber);
                mailTemplateBody = mailTemplateBody.Replace("##Message##", model.Message);
                mailTemplateBody = mailTemplateBody.Replace("##USEREMAIL##", model.Email);
                mailTemplateBody = mailTemplateBody.Replace("##USERNAME##", model.Name);

                // get Master Template Details
                var masterTemplate = GetMasterTemplate();

                masterTemplate = masterTemplate.Replace("##CONTENT##", mailTemplateBody);

                // set master template constact logo links code here
                masterTemplate = SetAppSettings(masterTemplate);
                // master template code here

                // smtp code here
                var smtpOptions = _emailSettingOptions.SmtpOptions;
                if (!string.IsNullOrWhiteSpace(model.Email))
                {
                    // setting from name and from email to toName and toEmail as these email and name 
                    // are of admin side email on which user's contact us support mail will be send
                    // so to avoid confusion setting in another variable.
                    var toEmail = _emailSettingOptions.AdministratorContactMail;
                    var toName = "Legal-4-Creatives";

                    await _emailSender.SendAsync(model.Email, model.Name, toEmail, toName,
                                                 mailTemplate.Subject, masterTemplate, null
                                                 , _emailSettingOptions.SmtpOptions.BccName
                                                 , _emailSettingOptions.SmtpOptions.BccEmail);
                    respone.Data = true;
                    respone.Status = true;
                    respone.Message = Messages.Success;
                }
            }
            catch (Exception ex)
            {
                respone.Status = false;
                respone.Message = ex.Message;
            }
            return respone;
        }


        /// <summary>
        /// Sends newsletter subscription mail
        /// </summary>
        /// <param name="email">The email.</param>
        public async Task<ResponseData<bool>> SendNewsLetterSubscriptionMail(string email)
        {
            var response = new ResponseData<bool>();
            try
            {
                var mailTemplate = await _lCContext.EmailTemplate.FirstOrDefaultAsync(x => x.Key == EmailTemplateConstants.NewsLetterSubscriptionKey);
                var mailTemplateBody = mailTemplate.Body;
                // get Master Template Details
                var masterTemplate = GetMasterTemplate();

                masterTemplate = masterTemplate.Replace("##CONTENT##", mailTemplateBody);

                // set master template constact logo links code here
                masterTemplate = SetAppSettings(masterTemplate);
                // master template code here

                // smtp code here
                var smtpOptions = _emailSettingOptions.SmtpOptions;
                if (!string.IsNullOrWhiteSpace(email))
                {
                    await _emailSender.SendAsync(smtpOptions.FromEmail, smtpOptions.FromName, email, email
                          , mailTemplate.Subject, masterTemplate, null
                          , _emailSettingOptions.SmtpOptions.BccName
                          , _emailSettingOptions.SmtpOptions.BccEmail);
                }
                response.Status = true;
                response.Data = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
                Serilog.Log.Error(ex, ex.Message);
            }
            return response;
        }



        /// <summary>
        /// subscribe news letter to user
        /// </summary>
        /// <returns></returns>
        public ResponseData<bool> AddNewsLetter(string email)
        {
            var response = new ResponseData<bool>();
            try
            {
                var entity = new NewsLetter()
                {
                    Id = Guid.NewGuid().ToString(),
                    Email = email,
                    Status = (short)Status.Active
                };
                _lCContext.Add(entity);
                _lCContext.SaveChanges();
                response.Status = true;
                response.Data = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }

        #endregion

        #region || *** Private Methods *** ||
        private string GetMasterTemplate()
        {
            var masterTemplateBody = _lCContext.EmailTemplate.FirstOrDefault(x => x.Key == EmailTemplateConstants.MasterEmailTemplateKey).Body;
            return masterTemplateBody;
        }

        // Master template Static header footer links settings
        private string SetAppSettings(string content)
        {
            content = content.Replace("##FACEBOOKURL##", _appSettings.FacebookUrl);
            content = content.Replace("##TWITTERURL##", _appSettings.TwitterUrl);
            content = content.Replace("##INSTAGRAMURL##", _appSettings.InstagramUrl);
            content = content.Replace("##LINKEDINURL##", _appSettings.LinkedinUrl);
            content = content.Replace("##SITEURL##", _appSettings.SiteURL);
            content = content.Replace("##COPYRIGHTYEAR##", DateTime.UtcNow.ToLocal().Year.ToString());
            return content;
        }
        #endregion
    }
}
