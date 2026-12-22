using BusinessObject.DTOs.Reaction;
using BusinessObject.Models;
using BusinessObject.Services.ReactionServices;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReactionController : ControllerBase
    {
        private readonly IReactionServices _reactionServices;
        public ReactionController(IReactionServices reactionServices)
        {
            _reactionServices = reactionServices;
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

        [HttpGet("news/{newsId}")]
        public async Task<IActionResult> GetAllReactionsByNewsId(Guid newsId)
        {
            var result = await _reactionServices.GetAllReactionsByNewsId(newsId);
            return this.FromResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReactionById(Guid id)
        {
            var result = await _reactionServices.GetReactionById(id);
            return this.FromResult(result);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateReaction([FromBody] ReactionCreateDto reactionCreateDto)
        {
            var user = CurrentUser();
            var result = await _reactionServices.CreateReaction(reactionCreateDto, user.UserId);
            return FromResult(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReaction(Guid id, [FromBody] ReactionUpdateDto reactionUpdateDto)
        {
            var user = CurrentUser();
            var result = await _reactionServices.UpdateReaction(id, reactionUpdateDto, user.UserId, user.IsAdmin);
            return FromResult(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReaction(Guid id)
        {
            var user = CurrentUser();
            var result = await _reactionServices.DeleteReaction(id, user.UserId, user.IsAdmin);
            return FromResult(result);
        }
    }
}
