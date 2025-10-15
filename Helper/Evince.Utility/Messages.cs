namespace Evince.Utility
{
    /// <summary>
    /// Generic Messages Class
    /// </summary>
    public static class Messages
    {
        public static string Inserted { get; } = "{0} has successfully created";
        public static string Updated { get; } = "{0} has successfully updated";
        public static string Deleted { get; } = "{0} has successfully deleted";
        public static string AlreadyExist { get; } = "{0} already exist";
        public static string Assigned { get; } = "{0} allocation successfully updated";

        public static string Success { get; } = "Success";
        public static string Error { get; } = "Internal Error";
        public static string NoRecordFound { get; } = "No Record Found";
        public static string RecordFound { get; } = "Record Found";

        public static string NoIconFound { get; } = "No Icon Found";
        public static string NoFileFound { get; } = "No File Found";
        public static string ChangePassword { get; } = "Password changed successfully";
    }   
         
}
