namespace Evince.FileUploader.Minio
{
    /// <summary>
    /// Minio Options
    /// </summary>
    public class MinioOptions
    {
        public string Url { get; set; }
        public string Minio_EndPoint { get; set; }
        public string Minio_AccessKey { get; set; }
        public string Minio_SecretKey { get; set; }
        public string Minio_Bucket { get; set; }
        public string Document_Storage { get; set; }
        public string Report_Storage { get; set; }
        public string UserProfile_Storage { get; set; }
        public string PaymentDoc_Storage { get; set; }
        public string ImageUrl { get; set; }
    }
}
