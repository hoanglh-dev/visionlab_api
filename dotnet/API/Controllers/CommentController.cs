using BusinessObject.DTOs.Comment;
using BusinessObject.Models;
using BusinessObject.Services.CommentServices;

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

        private (string UserId, string Name, bool IsAdmin) CurrentUser()
        {
            return (
                User.FindFirst("userid")?.Value ?? string.Empty,
                User.FindFirst("name")?.Value ?? "Anonymous",
                User.FindFirst("role")?.Value == "Admin"
            );
        }

        private IActionResult FromResult(ResultModel result) =>
            result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);

        [HttpGet("news/{newsId}")]
        public async Task<IActionResult> GetAllCommentsByNewsId(Guid newsId)
        {
            var result = await _commentServices.GetAllCommentsByNewsId(newsId);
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
            var user = CurrentUser();
            var result = await _commentServices.CreateComment(commentCreateDto, user.UserId, user.Name);
            return FromResult(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(Guid id, [FromBody] CommentUpdateDto commentUpdateDto)
        {
            var user = CurrentUser();
            var result = await _commentServices.UpdateComment(id, commentUpdateDto, user.UserId, user.IsAdmin);
            return FromResult(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var user = CurrentUser();
            var result = await _commentServices.DeleteComment(id, user.UserId, user.IsAdmin);
            return FromResult(result);
        }
    }
}
