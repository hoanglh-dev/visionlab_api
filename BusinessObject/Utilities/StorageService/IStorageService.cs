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
    }
}
