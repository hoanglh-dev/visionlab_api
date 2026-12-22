using System;
using System.Threading.Tasks;

using BusinessObject.DTOs.Reply;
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

        [HttpGet("comment/{commentId}")]
        public async Task<IActionResult> GetAllRepliesByCommentId(Guid commentId)
        {
            var result = await _replyServices.GetAllRepliesByCommentId(commentId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReplyById(Guid id)
        {
            var result = await _replyServices.GetReplyById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReply([FromBody] ReplyCreateDto replyCreateDto)
        {
            var result = await _replyServices.CreateReply(replyCreateDto);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReply(Guid id, [FromBody] ReplyUpdateDto replyUpdateDto)
        {
            var result = await _replyServices.UpdateReply(id, replyUpdateDto);
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReply(Guid id)
        {
            var result = await _replyServices.DeleteReply(id);
            return Ok(result);
        }
    }
}