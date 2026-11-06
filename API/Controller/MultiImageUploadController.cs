using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BusinessObject.Models;
using BusinessObject.Utilities.StorageService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace API.Controller
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MultiImageUploadController : ControllerBase
    {
        private readonly IStorageService _storageService;

        public MultiImageUploadController(IStorageService storageService)
        {
            _storageService = storageService;
        }

        [HttpPost("news")]
        public async Task<IActionResult> UploadNewsImages(List<IFormFile> files)
        {
            try
            {
                if (files == null || !files.Any() || files.All(f => f.Length == 0))
                {
                    return BadRequest(new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "No files were uploaded"
                    });
                }

                // Kiểm tra loại file
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                foreach (var file in files)
                {
                    var fileExtension = Path.GetExtension(file.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return BadRequest(new ResultModel
                        {
                            IsSuccess = false,
                            Code = 400,
                            Message = $"File '{file.FileName}' with extension '{fileExtension}' is not allowed. Only {string.Join(", ", allowedExtensions)} are allowed."
                        });
                    }
                }

                // Upload và lưu files vào thư mục news
                List<string> fileUrls = await _storageService.UploadFilesToStorage(files, "news");

                return Ok(new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = $"{fileUrls.Count} images uploaded successfully",
                    Data = fileUrls
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        [HttpPost("publications")]
        public async Task<IActionResult> UploadPublicationImages(List<IFormFile> files)
        {
            try
            {
                if (files == null || !files.Any() || files.All(f => f.Length == 0))
                {
                    return BadRequest(new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "No files were uploaded"
                    });
                }

                // Kiểm tra loại file
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".pdf" };
                foreach (var file in files)
                {
                    var fileExtension = Path.GetExtension(file.FileName).ToLower();
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return BadRequest(new ResultModel
                        {
                            IsSuccess = false,
                            Code = 400,
                            Message = $"File '{file.FileName}' with extension '{fileExtension}' is not allowed. Only {string.Join(", ", allowedExtensions)} are allowed."
                        });
                    }
                }

                // Upload và lưu files vào thư mục publications
                List<string> fileUrls = await _storageService.UploadFilesToStorage(files, "publications");

                return Ok(new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = $"{fileUrls.Count} files uploaded successfully",
                    Data = fileUrls
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }
    }
} 