
using BusinessObject.DTOs.NewsCategory;
using BusinessObject.Services.NewsCategoryServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsCategoryController : ControllerBase
    {
        private readonly INewsCategoryServices _newsCategoryServices;
        
        public NewsCategoryController(INewsCategoryServices newsCategoryServices)
        {
            _newsCategoryServices = newsCategoryServices;
        }
        
        [HttpGet]
        public async Task<IActionResult> GetAllCategories([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _newsCategoryServices.GetAllCategories(page, pageSize);
            return this.FromResult(result);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(Guid id)
        {
            var result = await _newsCategoryServices.GetCategoryById(id);
            return this.FromResult(result);
        }
        
        [HttpGet("slug/{slug}")]
        public async Task<IActionResult> GetCategoryBySlug(string slug)
        {
            var result = await _newsCategoryServices.GetCategoryBySlug(slug);
            return this.FromResult(result);
        }
        
        [HttpGet("name/{name}")]
        public async Task<IActionResult> GetCategoryByName(string name)
        {
            var result = await _newsCategoryServices.GetCategoryByName(name);
            return this.FromResult(result);
        }
        
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateCategory(NewsCategoryCreateDto categoryDto)
        {
            var result = await _newsCategoryServices.CreateCategory(categoryDto);
            return this.FromResult(result);
        }
        
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(Guid id, NewsCategoryUpdateDto categoryDto)
        {
            var result = await _newsCategoryServices.UpdateCategory(id, categoryDto);
            return this.FromResult(result);
        }
        
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id)
        {
            var result = await _newsCategoryServices.DeleteCategory(id);
            return this.FromResult(result);
        }
    }
} 