using System;
using System.Threading.Tasks;

using BusinessObject.DTOs.Reaction;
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

        [HttpGet("news/{newsId}")]
        public async Task<IActionResult> GetAllReactionsByNewsId(Guid newsId)
        {
            var result = await _reactionServices.GetAllReactionsByNewsId(newsId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetReactionById(Guid id)
        {
            var result = await _reactionServices.GetReactionById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReaction([FromBody] ReactionCreateDto reactionCreateDto)
        {
            var result = await _reactionServices.CreateReaction(reactionCreateDto);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateReaction(Guid id, [FromBody] ReactionUpdateDto reactionUpdateDto)
        {
            var result = await _reactionServices.UpdateReaction(id, reactionUpdateDto);
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReaction(Guid id)
        {
            var result = await _reactionServices.DeleteReaction(id);
            return Ok(result);
        }
    }
}