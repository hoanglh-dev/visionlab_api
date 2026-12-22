using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using BusinessObject.DTOs.Comment;
using BusinessObject.Models;
using DataAccess.Models;
using DataAccess.Repositories.CommentRepository;

namespace BusinessObject.Services.CommentServices
{
    public class CommentServices : ICommentServices
    {
        private readonly ICommentRepository _commentRepository;
        public CommentServices(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public async Task<ResultModel> GetAllCommentsByNewsId(Guid newsId)
        {
            var comments = await _commentRepository.GetAll();
            var filtered = comments.Where(c => c.NewsId == newsId && (c.IsDeleted == null || c.IsDeleted == false)).ToList();
            var commentDtos = filtered.Select(c => MapToDto(c)).ToList();
            return new ResultModel { IsSuccess = true, Code = 200, Data = commentDtos };
        }

        public async Task<ResultModel> GetCommentById(Guid id)
        {
            var comment = await _commentRepository.Get(id);
            if (comment == null || (comment.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment not found" };
            var commentDto = MapToDto(comment);
            return new ResultModel { IsSuccess = true, Code = 200, Data = commentDto };
        }

        public async Task<ResultModel> CreateComment(CommentCreateDto commentCreateDto)
        {
            var comment = new Comment
            {
                Id = Guid.NewGuid(),
                NewsId = commentCreateDto.NewsId,
                AuthorName = commentCreateDto.AuthorName,
                Content = commentCreateDto.Content,
                Token = commentCreateDto.Token,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            await _commentRepository.Insert(comment);
            return new ResultModel { IsSuccess = true, Code = 201, Message = "Comment created", Data = comment.Id };
        }

        public async Task<ResultModel> UpdateComment(Guid id, CommentUpdateDto commentUpdateDto)
        {
            var existing = await _commentRepository.Get(id);
            if (existing == null || (existing.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment not found" };

            existing.Content = commentUpdateDto.Content;
            existing.AuthorName = commentUpdateDto.AuthorName;
            existing.Token = commentUpdateDto.Token;

            await _commentRepository.Update(existing);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Comment updated" };
        }

        public async Task<ResultModel> DeleteComment(Guid id)
        {
            var comment = await _commentRepository.Get(id);
            if (comment == null )
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment not found" };
            await _commentRepository.Remove(comment);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Comment deleted" };
        }

        private CommentDto MapToDto(Comment comment)
        {
            return new CommentDto
            {
                Id = comment.Id,
                NewsId = comment.NewsId,
                AuthorName = comment.AuthorName,
                Content = comment.Content,
                Token = comment.Token,
                IsDeleted = comment.IsDeleted,
                CreatedAt = comment.CreatedAt
            };
        }
    }
}