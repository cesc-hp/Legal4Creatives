namespace Evince.EmailSender.Smtp
{
    /// <summary>
    /// Smtp Options Class
    /// </summary>
    public class SmtpOptions
    {
        public bool EnableSsl { get; set; }
        public string Host { get; set; }
        public int Port { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string FromEmail { get; set; }
        public string FromName { get; set; }
        public string BccName { get; set; }
        public string BccEmail { get; set; }
    }
}
