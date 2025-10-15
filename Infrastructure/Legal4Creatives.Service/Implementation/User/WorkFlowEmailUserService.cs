using Evince.EmailSender;
using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Service.Contract.User;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Implementation.User
{
    /// <summary>
    /// Workflow Email Service User
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class WorkFlowEmailUserService : IWorkFlowEmailUserService
    {
        #region || *** Private Variables *** ||
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly EmailSettings _emailSettingOptions;
        private readonly IEmailService _emailSender;
        private readonly LCContext _lCContext;
        private readonly AppSettings _appSettings;
        #endregion

        #region || *** CTOR *** ||
        public WorkFlowEmailUserService(IWebHostEnvironment hostingEnvironment, IEmailService emailSender,
            IOptions<EmailSettings> emailSettingOptions, LCContext lCContext,
            IOptions<AppSettings> appSettings)
        {
            _hostingEnvironment = hostingEnvironment;
            _emailSender = emailSender;
            _emailSettingOptions = emailSettingOptions.Value;
            _lCContext = lCContext;
            _appSettings = appSettings.Value;
        }
        #endregion

        #region || *** Methods *** ||
        public async Task SendMailForgotPassword(string email, string username, string forgotPasswordUrl)
        {
            try
            {
                var mailTemplate = await _lCContext.EmailTemplate.FirstOrDefaultAsync(x => x.Key == EmailTemplateConstants.ForgotPasswordEmailTemplateKey);
                var mailTemplateBody = mailTemplate.Body;
                mailTemplateBody = mailTemplateBody.Replace("##FORGOTPASSWORDLINK##", forgotPasswordUrl);
                mailTemplateBody = mailTemplateBody.Replace("##USERNAME##", username);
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
                    await _emailSender.SendAsync(smtpOptions.FromEmail, smtpOptions.FromName, email, username
                          , mailTemplate.Subject, masterTemplate, null
                          , _emailSettingOptions.SmtpOptions.BccName
                          , _emailSettingOptions.SmtpOptions.BccEmail);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
            }
        }

        /// <summary>
        /// Sends the mail forgot password.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="username">The username.</param>
        /// <param name="confirmationCallbackURL">The forgot password URL.</param>
        public async Task SendEmailConfirmationLink(string email, string username, string confirmationCallbackURL)
        {
            try
            {
                var mailTemplate = await _lCContext.EmailTemplate.FirstOrDefaultAsync(x => x.Key == EmailTemplateConstants.EmailConfirmationKey);
                var mailTemplateBody = mailTemplate.Body;
                mailTemplateBody = mailTemplateBody.Replace("##EMAILCONFIRMATIONLINK##", confirmationCallbackURL);
                mailTemplateBody = mailTemplateBody.Replace("##USERNAME##", username);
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
                    await _emailSender.SendAsync(smtpOptions.FromEmail, smtpOptions.FromName, email, username
                          , mailTemplate.Subject, masterTemplate, null
                          , _emailSettingOptions.SmtpOptions.BccName
                          , _emailSettingOptions.SmtpOptions.BccEmail);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
            }
        }


        /// <summary>
        /// Sends user welcome email.
        /// </summary>
        /// <param name="email">The email.</param>
        /// <param name="username">The username.</param>
        /// <param name="confirmationCallbackURL">The forgot password URL.</param>
        public async Task SendUserWelcomeEmail(string email, string username, string siteloginURL)
        {
            try
            {
                var mailTemplate = await _lCContext.EmailTemplate.FirstOrDefaultAsync(x => x.Key == EmailTemplateConstants.WelcomeEmailKey);
                var mailTemplateBody = mailTemplate.Body;
                mailTemplateBody = mailTemplateBody.Replace("##SITELOGINURL##", siteloginURL);
                mailTemplateBody = mailTemplateBody.Replace("##USERNAME##", username);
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
                    await _emailSender.SendAsync(smtpOptions.FromEmail, smtpOptions.FromName, email, username
                          , mailTemplate.Subject, masterTemplate, null
                          , _emailSettingOptions.SmtpOptions.BccName
                          , _emailSettingOptions.SmtpOptions.BccEmail);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
            }

        }

        public async Task SendUserServicePurchaseMail(List<string> purchasedServiceIds, string userId, bool IsPromoCodeApplied, string promoCode, decimal discountAmount)
        {
            try
            {
                var mailTemplate = await _lCContext.EmailTemplate.FirstOrDefaultAsync(x => x.Key == EmailTemplateConstants.UserServicePurchaseEmailKey);
                var userData = _lCContext.AspNetUsers.Where(x => x.Id == userId).Select(x => new
                {
                    Email = x.Email,
                    FirstName = x.FirstName,
                    LastName = x.LastName
                }).FirstOrDefaultAsync();
                var mailTemplateBody = mailTemplate.Body;
                mailTemplateBody = mailTemplateBody.Replace("##USERNAME##", userData.Result.FirstName + " " + userData.Result.LastName);

                // dynamically create html table body for services
                var servicesDetails = _lCContext.Services.AsQueryable();
                var purchaseServiceListDetails = servicesDetails.Where(item => purchasedServiceIds.Contains(item.Id))
                           .Select(x => new
                           {
                               ServiceName = x.ServiceName,
                               Price = x.Price
                           }).ToList();

                // use string builder to create dynamic HTML
                var builder = new StringBuilder();
                builder.Append(@"<table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"">");
                builder.Append(@"<tr><td align=""left"" height=""25"" style=""height:25px; line-height:25px;"">&nbsp;</td><td align=""left"" height=""25"" style=""height:25px; line-height:25px;"">&nbsp;</td></tr>");
                builder.Append(@"<tr><td align=""left"" style=""font-family:""Lato"", sans-serif; font-size:22px; font-weight:700; line-height:30px;"">Name</td><td align=""right"" style=""font-family:""Lato"", sans-serif; font-size:22px; font-weight:700; line-height:30px;"">Price</td></tr>");
                builder.Append(@"<tr><td align=""left"" height=""15"" style=""height:15px; line-height: 15px;"">&nbsp;</td><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td></tr>");
                builder.Append(@"<tr><td align=""center"" bgcolor=""#E2E2E2"" colspan=""2"" height=""2"" style=""height:2px; line-height:2px; padding:0;"" width=""100%""> &nbsp;</td></tr>");
                builder.Append(@"<tr><td align=""left"" height=""20"" style=""height:20px; line-height:20px;"">&nbsp;</td><td align=""left"" height=""20"" style=""height:20px; line-height:20px;"">&nbsp;</td></tr>");
                var totalAmount = 0;
                foreach (var item in purchaseServiceListDetails)
                {
                    totalAmount += item.Price;
                    builder.Append("<tr>");
                    builder.Append(@"<td align=""left"" style=""font-family:""Lato"", sans-serif; font-size:18px; font-weight:400; line-height:18px;"">" + item.ServiceName + "</td>");
                    builder.Append(@"<td align=""right"" style=""font-family:""Lato"", sans-serif; font-size:18px; font-weight:400; line-height:18px;""> $" + item.Price + "</td>");
                    builder.Append("</tr>");
                    builder.Append(@"<tr><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td></tr>");
                }

                // add row if the promocode is applied
                if (IsPromoCodeApplied)
                {
                    builder.Append("<tr>");
                    builder.Append(@"<td align=""left"" style=""font-family:""Lato"", sans-serif; font-size:18px; font-weight:400; line-height:18px;"">" + "Discount Applied (" + promoCode + ")" + "</td>");
                    builder.Append(@"<td align=""right"" style=""font-family:""Lato"", sans-serif; font-size:18px; font-weight:400; line-height:18px;""> $" + discountAmount.ToString() + "</td>");
                    builder.Append("</tr>");
                    builder.Append(@"<tr><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td></tr>");
                }
                builder.Append("<tr>");
                builder.Append(@$"<td align=""left"" style=""font-family:""Lato"", sans-serif; font-size:18px; font-weight:400; line-height:18px;"">Amount Paid</td>");
                builder.Append(@$"<td align=""right"" style=""font-family:""Lato"", sans-serif; font-size:18px; font-weight:400; line-height:18px;""> $" + (totalAmount - discountAmount).ToString() + "</td>");
                builder.Append("</tr>");
                builder.Append(@"<tr><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td></tr>");
                builder.Append("</table>");
                // set dynamic table to mail template body table token
                mailTemplateBody = mailTemplateBody.Replace("##SERVICEPURCHASEDETAILTABLE##", builder.ToString());

                // get Master Template Details
                var masterTemplate = GetMasterTemplate();

                masterTemplate = masterTemplate.Replace("##CONTENT##", mailTemplateBody);

                // set master template constact logo links code here
                masterTemplate = SetAppSettings(masterTemplate);
                // master template code here

                // smtp code here
                var smtpOptions = _emailSettingOptions.SmtpOptions;
                if (!string.IsNullOrWhiteSpace(userData.Result.Email))
                {
                    await _emailSender.SendAsync(smtpOptions.FromEmail, smtpOptions.FromName, userData.Result.Email, userData.Result.FirstName + " " + userData.Result.LastName
                          , mailTemplate.Subject, masterTemplate, null
                          , _emailSettingOptions.SmtpOptions.BccName
                          , _emailSettingOptions.SmtpOptions.BccEmail);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
            }
        }

        public async Task SendUserSubscriptionPurchaseMail(string email, string userName, string subscriptionName, decimal price, decimal discount, string promoCode)
        {
            try
            {
                var mailTemplate = await _lCContext.EmailTemplate.FirstOrDefaultAsync(x => x.Key == EmailTemplateConstants.UserSubscriptionPurchaseEmailKey);
                var mailTemplateBody = mailTemplate.Body;
                mailTemplateBody = mailTemplateBody.Replace("##USERNAME##", userName);
                mailTemplateBody = mailTemplateBody.Replace("##SUBSCRIPTIONNAME##", subscriptionName);
                mailTemplateBody = mailTemplateBody.Replace("##PRICE##", price.ToString());

                var builder = new StringBuilder();

                // add row if the promocode is applied
                if (discount > 0)
                {
                    builder.Append(@"<tr>");
                    builder.Append(@$"<td align=""left"" style="" font-family: 'Lato', sans-serif; font-size: 18px; font-weight: 400; line-height: 18px;"">Discount Applied ({promoCode})</td>");
                    builder.Append(@$"<td align=""right"" style="" font-family: 'Lato', sans-serif; font-size: 18px; font-weight: 400; line-height: 18px;"">${discount.ToString()}</td>");
                    builder.Append(@"</tr>");
                    builder.Append(@"<tr><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td></tr>");
                }
                builder.Append(@"<tr>");
                builder.Append(@$"<td align=""left"" style="" font-family: 'Lato', sans-serif; font-size: 18px; font-weight: 400; line-height: 18px;"">Amount Paid</td>");
                builder.Append(@$"<td align=""right"" style="" font-family: 'Lato', sans-serif; font-size: 18px; font-weight: 400; line-height: 18px;"">${(price - discount).ToString()}</td>");
                builder.Append(@"</tr>");
                builder.Append(@"<tr><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td><td align=""left"" height=""15"" style=""height:15px; line-height:15px;"">&nbsp;</td></tr>");
                mailTemplateBody = mailTemplateBody.Replace("<!--##DISCOUNTCONTENT##-->", builder.ToString());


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
                    await _emailSender.SendAsync(smtpOptions.FromEmail, smtpOptions.FromName, email, userName
                          , mailTemplate.Subject, masterTemplate, null
                          , _emailSettingOptions.SmtpOptions.BccName
                          , _emailSettingOptions.SmtpOptions.BccEmail);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
            }
        }

        public async Task SendUserSubscriptionCancelAcknowledgementMail(string email, string userName, string subscriptionName)
        {
            try
            {
                var mailTemplate = await _lCContext.EmailTemplate.FirstOrDefaultAsync(x => x.Key == EmailTemplateConstants.UserSubscriptionCancelEmailKey);
                var mailTemplateBody = mailTemplate.Body;
                mailTemplateBody = mailTemplateBody.Replace("##USERNAME##", userName);
                mailTemplateBody = mailTemplateBody.Replace("##SUBSCRIPTIONNAME##", subscriptionName);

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
                    await _emailSender.SendAsync(smtpOptions.FromEmail, smtpOptions.FromName, email, userName
                          , mailTemplate.Subject, masterTemplate, null
                          , _emailSettingOptions.SmtpOptions.BccName
                          , _emailSettingOptions.SmtpOptions.BccEmail);
                }
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex, ex.Message);
            }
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
            content = content.Replace("##YOUTUBE##", _appSettings.YoutubeUrl);
            content = content.Replace("##SITEURL##", _appSettings.SiteURL);
            content = content.Replace("##COPYRIGHTYEAR##", DateTime.UtcNow.ToLocal().Year.ToString());
            return content;
        }
        #endregion
    }
}
