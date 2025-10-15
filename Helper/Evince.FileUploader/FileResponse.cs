namespace Evince.FileUploader
{
    /// <summary>
    /// Response File Status Class
    /// </summary>
    public abstract class ResponseFileStatus
    {
        public bool Status { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Response Class
    /// </summary>
    /// <seealso cref="Evince.FileUploader.ResponseFileStatus" />
    public class Response : ResponseFileStatus
    {
        public ReponseFileData Data { get; set; }
    }

    /// <summary>
    /// Reponse File Data Class
    /// </summary>
    public class ReponseFileData
    {
        public string FileName { get; set; }
        public string Path { get; set; }
        public string ContentType { get; set; }
    }
    
}
