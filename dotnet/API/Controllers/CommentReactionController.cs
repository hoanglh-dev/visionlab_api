using BusinessObject.DTOs.CommentReaction;
using BusinessObject.Models;
using BusinessObject.Services.CommentReactionServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommentReactionController : ControllerBase
    {
        private readonly ICommentReactionServices _commentReactionServices;
        public CommentReactionController(ICommentReactionServices commentReactionServices)
        {
            _commentReactionServices = commentReactionServices;
        }

        private (string UserId, bool IsAdmin) CurrentUser()
        {
            return (
                User.FindFirst("userid")?.Value ?? string.Empty,
                User.FindFirst("role")?.Value == "Admin"
            );
        }

        private IActionResult FromResult(ResultModel result) =>
            result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);

        [HttpGet("comment/{commentId}")]
        public async Task<IActionResult> GetAllCommentReactionsByCommentId(Guid commentId)
        {
            var result = await _commentReactionServices.GetAllCommentReactionsByCommentId(commentId);
            return this.FromResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentReactionById(Guid id)
        {
            var result = await _commentReactionServices.GetCommentReactionById(id);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateCommentReaction([FromBody] CommentReactionCreateDto commentReactionCreateDto)
        {
            var user = CurrentUser();
            var result = await _commentReactionServices.CreateCommentReaction(commentReactionCreateDto, user.UserId);
            return FromResult(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCommentReaction(Guid id, [FromBody] CommentReactionUpdateDto commentReactionUpdateDto)
        {
            var user = CurrentUser();
            var result = await _commentReactionServices.UpdateCommentReaction(id, commentReactionUpdateDto, user.UserId, user.IsAdmin);
            return FromResult(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCommentReaction(Guid id)
        {
            var user = CurrentUser();
            var result = await _commentReactionServices.DeleteCommentReaction(id, user.UserId, user.IsAdmin);
            return FromResult(result);
        }
    }
}
