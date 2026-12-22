using BusinessObject.Helpers;

using BusinessObject.DTOs.CommentReaction;
using BusinessObject.Models;

using DataAccess.Models;
using DataAccess.Repositories.CommentReactionRepository;

namespace BusinessObject.Services.CommentReactionServices
{
    public class CommentReactionServices : ICommentReactionServices
    {
        private readonly ICommentReactionRepository _commentReactionRepository;
        public CommentReactionServices(ICommentReactionRepository commentReactionRepository)
        {
            _commentReactionRepository = commentReactionRepository;
        }

        public async Task<ResultModel> GetAllCommentReactionsByCommentId(Guid commentId)
        {
            var commentReactions = await _commentReactionRepository.GetAll();
            var filtered = commentReactions.Where(cr => cr.CommentId == commentId && (cr.IsDeleted == null || cr.IsDeleted == false)).ToList();
            var commentReactionDtos = filtered.Select(cr => MapToDto(cr)).ToList();
            return new ResultModel { IsSuccess = true, Code = 200, Data = commentReactionDtos };
        }

        public async Task<ResultModel> GetCommentReactionById(Guid id)
        {
            var commentReaction = await _commentReactionRepository.Get(id);
            if (commentReaction == null || (commentReaction.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment reaction not found" };
            var commentReactionDto = MapToDto(commentReaction);
            return new ResultModel { IsSuccess = true, Code = 200, Data = commentReactionDto };
        }

        public async Task<ResultModel> CreateCommentReaction(CommentReactionCreateDto commentReactionCreateDto, string userId)
        {
            var commentReaction = new CommentReaction
            {
                Id = Guid.NewGuid(),
                CommentId = commentReactionCreateDto.CommentId,
                ReactionType = commentReactionCreateDto.ReactionType,
                OwnerId = userId,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };
            
            await _commentReactionRepository.Insert(commentReaction);
            return new ResultModel { IsSuccess = true, Code = 201, Message = "Comment reaction created", Data = commentReaction.Id };
        }

        public async Task<ResultModel> UpdateCommentReaction(Guid id, CommentReactionUpdateDto commentReactionUpdateDto, string userId, bool isAdmin)
        {
            var existing = await _commentReactionRepository.Get(id);
            if (existing == null || (existing.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment reaction not found" };
            if (!Ownership.CanModify(existing.OwnerId, userId, isAdmin))
                return new ResultModel { IsSuccess = false, Code = 403, Message = "Forbidden" };
            
            existing.ReactionType = commentReactionUpdateDto.ReactionType;
            
            await _commentReactionRepository.Update(existing);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Comment reaction updated" };
        }

        public async Task<ResultModel> DeleteCommentReaction(Guid id, string userId, bool isAdmin)
        {
            var commentReaction = await _commentReactionRepository.Get(id);
            if (commentReaction == null)
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Comment reaction not found" };
            if (!Ownership.CanModify(commentReaction.OwnerId, userId, isAdmin))
                return new ResultModel { IsSuccess = false, Code = 403, Message = "Forbidden" };
            commentReaction.IsDeleted = true;
            await _commentReactionRepository.Update(commentReaction);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Comment reaction deleted" };
        }

        private CommentReactionDto MapToDto(CommentReaction commentReaction)
        {
            return new CommentReactionDto
            {
                Id = commentReaction.Id,
                CommentId = commentReaction.CommentId,
                ReactionType = commentReaction.ReactionType,
                IsDeleted = commentReaction.IsDeleted,
                CreatedAt = commentReaction.CreatedAt
            };
        }
    }
} 