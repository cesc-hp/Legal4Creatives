using Evince.FileUploader.AzureBlob;
using Evince.FileUploader.Minio;
using Evince.FileUploader.AWS;
using Microsoft.Extensions.DependencyInjection;
using System;
using Evince.FileUploader.LocalStorage;

namespace Evince.FileUploader
{
    /// <summary>
    /// Service Collection Extensions
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds the file uploader.
        /// </summary>
        /// <param name="services">The services.</param>
        /// <param name="fileUploadConfiguration">The file upload configuration.</param>
        /// <param name="defaultUploader">The default uploader.</param>
        public static void AddFileUploader(this IServiceCollection services, Action<object> fileUploadConfiguration = null, string defaultUploader = "")
        {
            if (fileUploadConfiguration != null)
                OptionsServiceCollectionExtensions.Configure(services, fileUploadConfiguration);

            string fileUploader = !string.IsNullOrEmpty(defaultUploader) ? defaultUploader : "MINIO";

            if (fileUploader.ToUpper() == "MINIO")
            {
                services.AddTransient<IFileUploader, MinioFileUploader>();
            }
            else if (fileUploader.ToUpper() == "AZUREBLOB")
            {
                services.AddTransient<IFileUploader, AzureBlobFileUploader>();
            }
            else if (fileUploader.ToUpper() == "AWS")
            {
                services.AddTransient<IFileUploader, AWSFileUploader>();
            }
            else if (fileUploader.ToUpper() == "LOCALFOLDER")
                services.AddTransient<IFileUploader, LocalStorageUploader>();
        }
    }
}
