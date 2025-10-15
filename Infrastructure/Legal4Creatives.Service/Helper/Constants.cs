namespace Legal4Creatives.Service.Helper
{
    /// <summary>
    /// User Role Constants
    /// </summary>
    public static class Constants
    {
        public const string AdminRole = "Admin";
    }
    
    /// <summary>
    /// Email Details Class 
    /// </summary>
    public class EmailDetails
    {
        public const string SubjectForForgotPassword = "Reset Password - Legal 4 Creatives";
        #region emailtemplate path
        public const string EmailTemplateForgotPassword = @"\Admin\emailTemplateAdmin\ForgotPasswordEmailTemplate.html";
        #endregion
    }
}
