
using BusinessObject.DTOs.Publication;
using BusinessObject.Services.PublicationServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublicationController : ControllerBase
    {
        private readonly IPublicationServices _publicationServices;

        public PublicationController(IPublicationServices publicationServices)
        {
            _publicationServices = publicationServices;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPublications([FromQuery] string? publicationTypeName, [FromQuery] string? keyword, [FromQuery] int? year, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _publicationServices.GetAllPublications(publicationTypeName, keyword, year, page, pageSize);
            return this.FromResult(result);
        }

        // Trang chủ chỉ cần vài publication mới nhất + tổng số, tránh tải toàn bộ danh sách (~150 KB).
        [HttpGet("recent")]
        public async Task<IActionResult> GetRecentPublications([FromQuery] int limit = 3)
        {
            Response.Headers["Cache-Control"] = "public, max-age=300, stale-while-revalidate=600";
            var result = await _publicationServices.GetRecentPublications(limit);
            return this.FromResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPublicationById(string id)
        {
            var result = await _publicationServices.GetPublicationById(id);
            return this.FromResult(result);
        }

        [HttpGet("type/{typeId}")]
        public async Task<IActionResult> GetPublicationsByType(Guid typeId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _publicationServices.GetPublicationsByType(typeId, page, pageSize);
            return this.FromResult(result);
        }

        [HttpGet("author/{memberId}")]
        public async Task<IActionResult> GetPublicationsByAuthor(Guid memberId)
        {
            var result = await _publicationServices.GetPublicationsByAuthor(memberId);
            return this.FromResult(result);
        }

        [HttpGet("keyword/{keyword}")]
        public async Task<IActionResult> GetPublicationsByKeyword(string keyword)
        {
            var result = await _publicationServices.GetPublicationsByKeyword(keyword);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreatePublication(PublicationCreateDto publicationDto)
        {
            var result = await _publicationServices.CreatePublication(publicationDto);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePublication(Guid id, PublicationUpdateDto publicationDto)
        {
            var result = await _publicationServices.UpdatePublication(id, publicationDto);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePublication(Guid id)
        {
            var result = await _publicationServices.DeletePublication(id);
            return this.FromResult(result);
        }
    }
}