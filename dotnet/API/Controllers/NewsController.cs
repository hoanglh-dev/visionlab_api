
using BusinessObject.DTOs.News;
using BusinessObject.Services.NewsServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsController : ControllerBase
    {
        private readonly INewsServices _newsServices;
        public NewsController(INewsServices newsServices)
        {
            _newsServices = newsServices;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllNews([FromQuery] string? category = null, [FromQuery] string? keyword = null, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _newsServices.GetAllNews(category, keyword, page, pageSize);
            return this.FromResult(result);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNewsById(string id)
        {
            var result = await _newsServices.GetNewsById(id);
            return this.FromResult(result);
        }
        [HttpGet("detail/{id}")]
        public async Task<IActionResult> GetNewsDetailById(string id)
        {
            var result = await _newsServices.GetNewsDetailById(id);
            return this.FromResult(result);
        }
        [HttpGet("latest/{count}")]
        public async Task<IActionResult> GetLatestNews(int count)
        {
            var result = await _newsServices.GetLatestNews(count);
            return this.FromResult(result);
        }
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetNewsByCategory(string category)
        {
            var result = await _newsServices.GetNewsByCategory(category);
            return this.FromResult(result);
        }
        [HttpGet("author/{authorId}")]
        public async Task<IActionResult> GetNewsByAuthor(Guid authorId)
        {
            var result = await _newsServices.GetNewsByAuthor(authorId);
            return this.FromResult(result);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateNews(NewsReqDto newsReqDto)
        {
            var result = await _newsServices.CreateNews(newsReqDto);
            return this.FromResult(result);
        }
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNews(Guid id, NewsReqDto newsReqDto)
        {
            var result = await _newsServices.UpdateNews(id, newsReqDto);
            return this.FromResult(result);
        }
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNews(Guid id)
        {
            var result = await _newsServices.DeleteNews(id);
            return this.FromResult(result);
        }
    }
}