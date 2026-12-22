using BusinessObject.DTOs.Comment;
using BusinessObject.Models;
using BusinessObject.Services.CommentServices;

using API.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentController : ControllerBase
    {
        private readonly ICommentServices _commentServices;
        public CommentController(ICommentServices commentServices)
        {
            _commentServices = commentServices;
        }

        private IActionResult FromResult(ResultModel result) =>
            result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);

        [HttpGet("news/{newsId}")]
        public async Task<IActionResult> GetAllCommentsByNewsId(Guid newsId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _commentServices.GetAllCommentsByNewsId(newsId, page, pageSize);
            return this.FromResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentById(Guid id)
        {
            var result = await _commentServices.GetCommentById(id);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateComment([FromBody] CommentCreateDto commentCreateDto)
        {
            var user = User.CurrentUser();
            var result = await _commentServices.CreateComment(commentCreateDto, user.UserId, user.Name);
            return FromResult(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(Guid id, [FromBody] CommentUpdateDto commentUpdateDto)
        {
            var user = User.CurrentUser();
            var result = await _commentServices.UpdateComment(id, commentUpdateDto, user.UserId, user.IsAdmin);
            return FromResult(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var user = User.CurrentUser();
            var result = await _commentServices.DeleteComment(id, user.UserId, user.IsAdmin);
            return FromResult(result);
        }
    }
}
