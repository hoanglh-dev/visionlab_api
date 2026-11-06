using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Http;

namespace BusinessObject.Utilities.StorageService
{
    public class R2StorageService : IStorageService
    {
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucketName;
        private readonly string _publicEndpoint;

        public R2StorageService(StorageSettings settings)
        {
            // R2 chỉ hỗ trợ SigV4; mặc định SDK dùng SigV2 cho presigned URL.
            AWSConfigsS3.UseSignatureVersion4 = true;

            var config = new AmazonS3Config
            {
                ServiceURL = settings.Endpoint, // e.g. https://<account_id>.r2.cloudflarestorage.com
                ForcePathStyle = true,
                SignatureVersion = "v4"
            };
            
            _s3Client = new AmazonS3Client(settings.AccessKey, settings.SecretKey, config);
            _bucketName = settings.BucketName;
            _publicEndpoint = settings.PublicEndpoint;
        }

        public async Task<List<string>> UploadFilesToStorage(List<IFormFile> files, string filePath)
        {
            if (files == null || !files.Any())
                throw new ArgumentException("File list cannot be empty.", nameof(files));

            List<string> uploadedFileUrls = new List<string>();

            foreach (var file in files)
            {
                if (file?.Length == 0) continue;

                var objectName = GenerateObjectName(filePath, file.FileName);
                await UploadFile(file, objectName);
                uploadedFileUrls.Add(GenerateFileUrl(objectName));
            }

            return uploadedFileUrls;
        }

        public async Task<string> UploadOneFileToStorage(IFormFile file, string filePath)
        {
            if (file?.Length == 0)
                throw new ArgumentException("Invalid file.", nameof(file));

            var objectName = GenerateObjectName(filePath, file.FileName);
            await UploadFile(file, objectName);
            return GenerateFileUrl(objectName);
        }

        public async Task<Stream> DownloadFileFromStorage(string fileName, string filePath)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Invalid file name or path.");

            var objectName = $"{filePath}/{fileName}";
            var memoryStream = new MemoryStream();

            try
            {
                var request = new GetObjectRequest
                {
                    BucketName = _bucketName,
                    Key = objectName
                };

                using (var response = await _s3Client.GetObjectAsync(request))
                {
                    await response.ResponseStream.CopyToAsync(memoryStream);
                }
                memoryStream.Seek(0, SeekOrigin.Begin);
            }
            catch (AmazonS3Exception ex)
            {
                throw new Exception($"Error downloading file from R2 storage: {ex.Message}", ex);
            }

            return memoryStream;
        }

        public async Task<IEnumerable<string>> ListFilesFromStorage(string prefix)
        {
            if (string.IsNullOrEmpty(prefix)) 
                throw new ArgumentException("Prefix cannot be empty", nameof(prefix));

            var objectNames = new List<string>();
            try
            {
                var request = new ListObjectsV2Request
                {
                    BucketName = _bucketName,
                    Prefix = prefix
                };

                var response = await _s3Client.ListObjectsV2Async(request);
                foreach (var obj in response.S3Objects)
                {
                    objectNames.Add(obj.Key.Replace(prefix + "/", ""));
                }
            }
            catch (AmazonS3Exception ex)
            {
                throw new Exception($"Error listing files from R2 storage: {ex.Message}", ex);
            }

            return objectNames;
        }

        public async Task<bool> RemoveFileFromStorage(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl))
                throw new ArgumentException("Invalid file URL.", nameof(fileUrl));

            try
            {
                // Parse object name from the URL
                var uri = new Uri(fileUrl);
                var objectName = uri.AbsolutePath.TrimStart('/');

                var request = new DeleteObjectRequest
                {
                    BucketName = _bucketName,
                    Key = objectName
                };
                await _s3Client.DeleteObjectAsync(request);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error removing file from R2 storage: {ex.Message}", ex);
            }
        }

        public (string UploadUrl, string ObjectUrl) GeneratePresignedUploadUrl(string folder, string fileName, string contentType)
        {
            var objectName = GenerateObjectName(folder, fileName);

            var request = new GetPreSignedUrlRequest
            {
                BucketName = _bucketName,
                Key = objectName,
                Verb = HttpVerb.PUT,
                Expires = DateTime.UtcNow.AddMinutes(15),
                ContentType = contentType
            };

            var uploadUrl = _s3Client.GetPreSignedURL(request);
            return (uploadUrl, GenerateFileUrl(objectName));
        }

        public bool IsPublicUrlForFolder(string url, string folder)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
                return false;

            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                return false;

            if (!string.Equals(uri.Host, _publicEndpoint, StringComparison.OrdinalIgnoreCase))
                return false;

            return uri.AbsolutePath.StartsWith($"/{folder}/", StringComparison.OrdinalIgnoreCase);
        }

        private async Task UploadFile(IFormFile file, string objectName)
        {
            try
            {
                using (var stream = file.OpenReadStream())
                {
                    var request = new PutObjectRequest
                    {
                        BucketName = _bucketName,
                        Key = objectName,
                        InputStream = stream,
                        ContentType = file.ContentType,
                        // Tên object có GUID nên nội dung bất biến: cho CDN cache dài hạn.
                        Headers = { CacheControl = "public, max-age=31536000, immutable" },
                        DisablePayloadSigning = true
                    };
                    await _s3Client.PutObjectAsync(request);
                }
            }
            catch (AmazonS3Exception ex)
            {
                throw new Exception($"Error uploading file to R2 storage: {ex.Message}", ex);
            }
        }

        private string GenerateObjectName(string filePath, string fileName)
        {
            var safeFileName = Path.GetFileName(fileName);
            return $"{filePath}/{Guid.NewGuid():N}_{safeFileName}";
        }

        private string GenerateFileUrl(string objectName)
        {
            return $"https://{_publicEndpoint}/{objectName}";
        }
    }
}
