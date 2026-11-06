using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BusinessObject.Utilities.StorageService
{
    public interface IStorageService
    {
        Task<List<string>> UploadFilesToStorage(List<IFormFile> files, string filePath);
        Task<string> UploadOneFileToStorage(IFormFile file, string filePath);
        Task<Stream> DownloadFileFromStorage(string fileName, string filePath);
        Task<IEnumerable<string>> ListFilesFromStorage(string prefix);
        Task<bool> RemoveFileFromStorage(string fileUrl);

        /// <summary>
        /// Tạo URL PUT có chữ ký để client upload thẳng lên R2 (không đi qua API).
        /// </summary>
        (string UploadUrl, string ObjectUrl) GeneratePresignedUploadUrl(string folder, string fileName, string contentType);

        /// <summary>
        /// Kiểm tra URL có thuộc bucket public và đúng thư mục hay không.
        /// </summary>
        bool IsPublicUrlForFolder(string url, string folder);
    }
}
