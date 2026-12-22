using BusinessObject.DTOs.Reply;
using BusinessObject.Models;
using BusinessObject.Services.ReplyServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReplyController : ControllerBase
    {
        private readonly IReplyServices _replyServices;
        public ReplyController(IReplyServices replyServices)
        {
            _replyServices = replyServices;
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

        [HttpGet("comment/{commentId}")]
        public async Task<IActionResult> GetAllRepliesByCommentId(Guid commentId)
        {
            var result = await _replyServices.GetAllRepliesByCommentId(commentId);
            return this.FromResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReplyById(Guid id)
        {
            var result = await _replyServices.GetReplyById(id);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateReply([FromBody] ReplyCreateDto replyCreateDto)
        {
            var user = CurrentUser();
            var result = await _replyServices.CreateReply(replyCreateDto, user.UserId, user.Name);
            return FromResult(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReply(Guid id, [FromBody] ReplyUpdateDto replyUpdateDto)
        {
            var user = CurrentUser();
            var result = await _replyServices.UpdateReply(id, replyUpdateDto, user.UserId, user.IsAdmin);
            return FromResult(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReply(Guid id)
        {
            var user = CurrentUser();
            var result = await _replyServices.DeleteReply(id, user.UserId, user.IsAdmin);
            return FromResult(result);
        }
    }
}
