using System;
using System.Threading.Tasks;

using BusinessObject.DTOs.CommentReaction;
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

        [HttpGet("comment/{commentId}")]
        public async Task<IActionResult> GetAllCommentReactionsByCommentId(Guid commentId)
        {
            var result = await _commentReactionServices.GetAllCommentReactionsByCommentId(commentId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentReactionById(Guid id)
        {
            var result = await _commentReactionServices.GetCommentReactionById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCommentReaction([FromBody] CommentReactionCreateDto commentReactionCreateDto)
        {
            var result = await _commentReactionServices.CreateCommentReaction(commentReactionCreateDto);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCommentReaction(Guid id, [FromBody] CommentReactionUpdateDto commentReactionUpdateDto)
        {
            var result = await _commentReactionServices.UpdateCommentReaction(id, commentReactionUpdateDto);
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCommentReaction(Guid id)
        {
            var result = await _commentReactionServices.DeleteCommentReaction(id);
            return Ok(result);
        }
    }
} 