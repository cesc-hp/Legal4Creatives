using Evince.EmailSender.Smtp;

namespace Evince.EmailSender
{
    /// <summary>
    /// Email Settings Class
    /// </summary>
    public class EmailSettings
    {
        public SmtpOptions SmtpOptions { get; set; }
        public string SiteURL { get; set; }
        public string LogoURL { get; set; }
        public string AdministratorContactMail { get; set; }
    }
}
