
using BusinessObject.DTOs.Storage;
using BusinessObject.Models;
using BusinessObject.Utilities.StorageService;

using DataAccess.Repositories.MemberRepository;
using DataAccess.Repositories.NewsRepository;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ImageUploadController : ControllerBase
    {
        private readonly IStorageService _storageService;
        private readonly INewsRepository _newsRepository;
        private readonly IMemberRepository _memberRepository;
        public ImageUploadController(IStorageService storageService, INewsRepository newsRepository, IMemberRepository memberRepository)
        {
            _storageService = storageService;
            _newsRepository = newsRepository;
            _memberRepository = memberRepository;
        }

        [HttpPost("news/{newsId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadNewsImage([FromRoute] Guid newsId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "No file was uploaded"
                });
            }

            // Kiểm tra loại file
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = $"File extension '{fileExtension}' is not allowed. Only {string.Join(", ", allowedExtensions)} are allowed."
                });
            }

            // Upload và lưu file vào thư mục news
            string fileUrl = await _storageService.UploadOneFileToStorage(file, "news");
            var news = await _newsRepository.Get(newsId);
            if (news == null)
            {
                return NotFound(new ResultModel
                {
                    IsSuccess = false,
                    Code = 404,
                    Message = "News not found"
                });
            }

            news.ImageUrl = fileUrl;
            await _newsRepository.Update(news);

            return Ok(new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Image uploaded successfully",
                Data = fileUrl
            });
        }

        [HttpPost("members/{memberId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadMemberImage([FromRoute] Guid memberId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "No file was uploaded"
                });
            }

            // Kiểm tra loại file
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(fileExtension))
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = $"File extension '{fileExtension}' is not allowed. Only {string.Join(", ", allowedExtensions)} are allowed."
                });
            }

            // Upload và lưu file vào thư mục members
            string fileUrl = await _storageService.UploadOneFileToStorage(file, "members");
            var member = await _memberRepository.Get(memberId);
            if (member == null)
            {
                return NotFound(new ResultModel
                {
                    IsSuccess = false,
                    Code = 404,
                    Message = "Member not found"
                });
            }

            member.ProfileImageUrl = fileUrl;
            await _memberRepository.Update(member);
            return Ok(new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Image uploaded successfully",
                Data = fileUrl
            });
        }

        private static readonly string[] AllowedFolders = { "news", "members", "publications", "products" };
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        /// <summary>
        /// Trả về URL PUT có chữ ký để client upload thẳng lên R2, không đi qua API.
        /// </summary>
        [HttpGet("presign")]
        public IActionResult GetPresignedUploadUrl([FromQuery] string folder, [FromQuery] string fileName, [FromQuery] string contentType)
        {
            if (string.IsNullOrWhiteSpace(folder) || !AllowedFolders.Contains(folder.ToLowerInvariant()))
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = $"Folder is not allowed. Allowed: {string.Join(", ", AllowedFolders)}"
                });
            }

            var extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = $"File extension '{extension}' is not allowed. Allowed: {string.Join(", ", AllowedExtensions)}"
                });
            }

            if (string.IsNullOrWhiteSpace(contentType) || !contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "Only image content types are allowed"
                });
            }

            var (uploadUrl, objectUrl) = _storageService.GeneratePresignedUploadUrl(folder.ToLowerInvariant(), fileName!, contentType);

            return Ok(new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Presigned URL generated",
                Data = new { uploadUrl, objectUrl }
            });
        }

        [HttpPost("attach/news/{newsId}")]
        public async Task<IActionResult> AttachNewsImage([FromRoute] Guid newsId, [FromBody] AttachImageRequest request)
        {
            if (!_storageService.IsPublicUrlForFolder(request?.Url ?? string.Empty, "news"))
            {
                return BadRequest(new ResultModel { IsSuccess = false, Code = 400, Message = "Invalid image URL" });
            }

            var news = await _newsRepository.Get(newsId);
            if (news == null)
            {
                return NotFound(new ResultModel { IsSuccess = false, Code = 404, Message = "News not found" });
            }

            news.ImageUrl = request!.Url;
            await _newsRepository.Update(news);

            return Ok(new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Image attached successfully",
                Data = news.ImageUrl
            });
        }

        [HttpPost("attach/members/{memberId}")]
        public async Task<IActionResult> AttachMemberImage([FromRoute] Guid memberId, [FromBody] AttachImageRequest request)
        {
            if (!_storageService.IsPublicUrlForFolder(request?.Url ?? string.Empty, "members"))
            {
                return BadRequest(new ResultModel { IsSuccess = false, Code = 400, Message = "Invalid image URL" });
            }

            var member = await _memberRepository.Get(memberId);
            if (member == null)
            {
                return NotFound(new ResultModel { IsSuccess = false, Code = 404, Message = "Member not found" });
            }

            member.ProfileImageUrl = request!.Url;
            await _memberRepository.Update(member);

            return Ok(new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Image attached successfully",
                Data = member.ProfileImageUrl
            });
        }

        [HttpDelete("{filePath}")]
        public async Task<IActionResult> DeleteImage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "File path cannot be empty"
                });
            }

            if (!AllowedFolders.Any(folder => _storageService.IsPublicUrlForFolder(filePath, folder)))
            {
                return BadRequest(new ResultModel
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "File is not in an allowed folder"
                });
            }

            bool result = await _storageService.RemoveFileFromStorage(filePath);
            if (!result)
            {
                return StatusCode(500, new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = "Image could not be deleted"
                });
            }

            return Ok(new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Message = "Image deleted successfully"
            });
        }
    }
}