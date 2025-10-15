namespace Evince.FileUploader.AzureBlob
{
    /// <summary>
    /// Azure Blob Options
    /// </summary>
    public class AzureBlobOptions
    {
        public string BaseUri { get; set; }
        public string Token { get; set; }
        public string ConnectionString { get; set; }
        public string BlobBucket { get; set; }
    }
}
