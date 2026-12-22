using System;

namespace BusinessObject.Utilities.StorageService
{
    public class StorageSettings
    {
        public string Endpoint { get; set; } = null!;
        public string PublicEndpoint { get; set; } = null!;
        public string AccessKey { get; set; } = null!;
        public string SecretKey { get; set; } = null!;
        public string BucketName { get; set; } = null!;
    }
}
