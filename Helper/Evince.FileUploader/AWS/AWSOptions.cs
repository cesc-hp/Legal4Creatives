using System;
using System.Collections.Generic;
using System.Text;

namespace Evince.FileUploader.AWS
{
    /// <summary>
    /// AWS  S3 Storage Options
    /// </summary>
    public class AWSOptions
    {
        public string RegionName { get; set; }
        public string AccessKey { get; set; }
        public string SecretKey { get; set; }
        public string BucketName { get; set; }
        public string Document_Storage { get; set; }
        public string Report_Storage { get; set; }
        public string UserProfile_Storage { get; set; }
        public string PaymentDoc_Storage { get; set; }
        public string ImageUrl { get; set; }
    }
}
