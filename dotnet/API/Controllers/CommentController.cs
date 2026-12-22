using System;
using System.Threading.Tasks;

using BusinessObject.DTOs.Comment;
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

        [HttpGet("news/{newsId}")]
        public async Task<IActionResult> GetAllCommentsByNewsId(Guid newsId)
        {
            var result = await _commentServices.GetAllCommentsByNewsId(newsId);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentById(Guid id)
        {
            var result = await _commentServices.GetCommentById(id);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment([FromBody] CommentCreateDto commentCreateDto)
        {
            var result = await _commentServices.CreateComment(commentCreateDto);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(Guid id, [FromBody] CommentUpdateDto commentUpdateDto)
        {
            var result = await _commentServices.UpdateComment(id, commentUpdateDto);
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var result = await _commentServices.DeleteComment(id);
            return Ok(result);
        }
    }
}