
using BusinessObject.DTOs.Comment;
using BusinessObject.Models;

using DataAccess.Models;
using DataAccess.Repositories.CommentRepository;
using DataAccess.Repositories.NewsRepository;

namespace BusinessObject.Services.CommentServices
{
    public class CommentServices : ICommentServices
    {
        private readonly ICommentRepository _commentRepository;
        private readonly INewsRepository _newsRepository;
        public CommentServices(ICommentRepository commentRepository, INewsRepository newsRepository)
        {
            _commentRepository = commentRepository;
            _newsRepository = newsRepository;
        }

        public async Task<ResultModel> GetAllCommentsByNewsId(Guid newsId)
        {
            var comments = await _commentRepository.GetAllCommentsByNewsId(newsId);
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

        public async Task<ResultModel> CreateComment(CommentCreateDto commentCreateDto, string userId, string authorName)
        {
            var comment = new Comment
            {
                Id = Guid.NewGuid(),
                NewsId = commentCreateDto.NewsId,
                AuthorName = authorName,
                Content = commentCreateDto.Content,
                OwnerId = userId,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };

            return await _commentRepository.ExecuteInTransactionAsync(async () =>
            {
                await _commentRepository.Insert(comment);
                await _newsRepository.AdjustCommentsCount(comment.NewsId, 1);
                return new ResultModel { IsSuccess = true, Code = 201, Message = "Comment created", Data = comment.Id };
            });
        }

        public async Task<ResultModel> UpdateComment(Guid id, CommentUpdateDto commentUpdateDto, string userId, bool isAdmin)
        {
            var existing = await _commentRepository.Get(id);
            if (existing == null || (existing.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment not found" };
            if (!isAdmin && existing.OwnerId != userId)
                return new ResultModel { IsSuccess = false, Code = 403, Message = "Forbidden" };

            existing.Content = commentUpdateDto.Content;

            await _commentRepository.Update(existing);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Comment updated" };
        }

        public async Task<ResultModel> DeleteComment(Guid id, string userId, bool isAdmin)
        {
            var comment = await _commentRepository.Get(id);
            if (comment == null || (comment.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment not found" };
            if (!isAdmin && comment.OwnerId != userId)
                return new ResultModel { IsSuccess = false, Code = 403, Message = "Forbidden" };
            return await _commentRepository.ExecuteInTransactionAsync(async () =>
            {
                comment.IsDeleted = true;
                await _commentRepository.Update(comment);
                await _newsRepository.AdjustCommentsCount(comment.NewsId, -1);
                return new ResultModel { IsSuccess = true, Code = 200, Message = "Comment deleted" };
            });
        }

        private CommentDto MapToDto(Comment comment)
        {
            return new CommentDto
            {
                Id = comment.Id,
                NewsId = comment.NewsId,
                AuthorName = comment.AuthorName,
                Content = comment.Content,
                IsDeleted = comment.IsDeleted,
                CreatedAt = comment.CreatedAt
            };
        }
    }
}