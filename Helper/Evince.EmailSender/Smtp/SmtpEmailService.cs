using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Evince.EmailSender.Smtp
{
    /// <summary>
    /// Smtp Email Service
    /// </summary>
    /// <seealso cref="Evince.EmailSender.IEmailService" />
    public class SmtpEmailService : IEmailService
    {
        #region Private Variables
        private readonly IServiceProvider _serviceProvider;
        private readonly SmtpOptions _smtpOptions;
        private readonly ILogger<SmtpEmailService> _logger;
        private readonly EmailSettings _emailSenderOptions;
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="SmtpEmailService"/> class.
        /// </summary>
        /// <param name="emailSenderOptions">The email sender options.</param>
        /// <param name="serviceProvider">The service provider.</param>
        /// <param name="logger">The logger.</param>
        public SmtpEmailService(IOptions<EmailSettings> emailSenderOptions, IServiceProvider serviceProvider, ILogger<SmtpEmailService> logger)
        {
            _serviceProvider = serviceProvider;
            _emailSenderOptions = emailSenderOptions.Value;
            _logger = logger;
            _smtpOptions = _emailSenderOptions.SmtpOptions;
        }
        #endregion

        /// <summary>
        /// Sends the asynchronous.
        /// </summary>
        /// <param name="fromEmail">From email.</param>
        /// <param name="fromName">From name.</param>
        /// <param name="toEmail">To email.</param>
        /// <param name="toName">To name.</param>
        /// <param name="subject">The subject.</param>
        /// <param name="message">The message.</param>
        public async Task SendAsync(string fromEmail, string fromName, string toEmail, string toName, string subject, string message)
        {           
    
            var emailMessage = new MimeMessage();
            emailMessage.From.Add(new MailboxAddress(fromName, fromEmail));

            var emails = toEmail.Split(",");
            foreach (string email in emails)
                emailMessage.To.Add(new MailboxAddress(toName, email));

            emailMessage.Subject = subject;
            var builder = new BodyBuilder
            {
                HtmlBody = message
            };

            emailMessage.Body = builder.ToMessageBody();
            await Task.Run(async () =>
            {
                using (var client = new SmtpClient())
                {
                    try
                    {
                        if (_smtpOptions.EnableSsl)
                            await client.ConnectAsync(_smtpOptions.Host, _smtpOptions.Port, SecureSocketOptions.StartTls);
                        else
                            await client.ConnectAsync(_smtpOptions.Host, _smtpOptions.Port, SecureSocketOptions.None);
                        await client.AuthenticateAsync(_smtpOptions.UserName, _smtpOptions.Password);
                        await client.SendAsync(emailMessage);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred during email send");
                    }
                    finally
                    {
                        try
                        {
                            await client.DisconnectAsync(true);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error occurred during during disconnect from email client");
                        }
                    }
                }
            });

        }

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
        public async Task SendAsync(string fromEmail, string fromName, string toEmail, string toName, string subject, string message, Dictionary<string, string> attachments)
        {
            var emailMessage = new MimeMessage();

            emailMessage.From.Add(new MailboxAddress(fromName, fromEmail));
            var emails = toEmail.Split(",");
            foreach (string email in emails)
            {
                emailMessage.To.Add(new MailboxAddress(toName, email));
            }


            emailMessage.Subject = subject;
            var builder = new BodyBuilder
            {
                HtmlBody = message
            };

            if (attachments != null)
            {
                foreach (KeyValuePair<string, string> attachment in attachments)
                {
                    HttpClient _client = new HttpClient();
                    var requestMessage = new HttpRequestMessage(HttpMethod.Get, attachment.Value);
                    var response = await _client.SendAsync(requestMessage);
                    var stream = await response.Content.ReadAsStreamAsync();
                    builder.Attachments.Add(attachment.Key, stream);
                }
            }
            emailMessage.Body = builder.ToMessageBody();
            await Task.Run(async () =>
            {
                using (var client = new SmtpClient())
                {
                    try
                    {
                        if (_smtpOptions.EnableSsl)
                            await client.ConnectAsync(_smtpOptions.Host, _smtpOptions.Port, SecureSocketOptions.StartTls);
                        else
                            await client.ConnectAsync(_smtpOptions.Host, _smtpOptions.Port, SecureSocketOptions.None);
                        await client.AuthenticateAsync(_smtpOptions.UserName, _smtpOptions.Password);
                        await client.SendAsync(emailMessage);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred during email send");
                    }
                    finally
                    {
                        try
                        {
                            await client.DisconnectAsync(true);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error occurred during during disconnect from email client");
                        }
                    }
                }
            });
        }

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
        public async Task SendAsync(string fromEmail, string fromName, string toEmail, string toName, string subject, string message, Dictionary<string, string> attachments, string bccName, string bccEmail)
        {
            var emailMessage = new MimeMessage();

            emailMessage.From.Add(new MailboxAddress(fromName, fromEmail));
            var emails = toEmail.Split(",");
            foreach (string email in emails)
                emailMessage.To.Add(new MailboxAddress(toName, email));

            if (!string.IsNullOrWhiteSpace(bccEmail))
            {
                var bccemails = bccEmail.Split(",");
                foreach (string email in bccemails)
                    emailMessage.Bcc.Add(new MailboxAddress(bccName, email));
            }

            emailMessage.Subject = subject;
            var builder = new BodyBuilder
            {
                HtmlBody = message
            };

            if (attachments != null)
            {
                foreach (KeyValuePair<string, string> attachment in attachments)
                {
                    HttpClient _client = new HttpClient();
                    var requestMessage = new HttpRequestMessage(HttpMethod.Get, attachment.Value);
                    var response = await _client.SendAsync(requestMessage);
                    var stream = await response.Content.ReadAsStreamAsync();
                    builder.Attachments.Add(attachment.Key, stream);
                }
            }
            emailMessage.Body = builder.ToMessageBody();
            await Task.Run(async () =>
            {
                using (var client = new SmtpClient())
                {
                    try
                    {
                        if (_smtpOptions.EnableSsl)
                            await client.ConnectAsync(_smtpOptions.Host, _smtpOptions.Port, SecureSocketOptions.StartTls);
                        else
                            await client.ConnectAsync(_smtpOptions.Host, _smtpOptions.Port, SecureSocketOptions.None);
                        await client.AuthenticateAsync(_smtpOptions.UserName, _smtpOptions.Password);
                        await client.SendAsync(emailMessage);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred during email send");
                    }
                    finally
                    {
                        try
                        {
                            await client.DisconnectAsync(true);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error occurred during during disconnect from email client");
                        }
                    }
                }
            });
        }
    }
}
