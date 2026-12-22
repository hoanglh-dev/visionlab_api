using BusinessObject.DTOs.CommentReaction;
using BusinessObject.Helpers;
using BusinessObject.Models;
using BusinessObject.Services.SocialServices;

using DataAccess.Models;
using DataAccess.Repositories.CommentReactionRepository;

namespace BusinessObject.Services.CommentReactionServices
{
    public class CommentReactionServices : SocialServiceBase<CommentReaction>, ICommentReactionServices
    {
        private readonly ICommentReactionRepository _commentReactionRepository;

        public CommentReactionServices(ICommentReactionRepository commentReactionRepository)
            : base(commentReactionRepository)
        {
            _commentReactionRepository = commentReactionRepository;
        }

        protected override string EntityName => "Comment reaction";
        protected override string NotFoundMessage => "Comment reaction not found";
        protected override Guid IdOf(CommentReaction entity) => entity.Id;
        protected override string? OwnerOf(CommentReaction entity) => entity.OwnerId;
        protected override bool IsDeleted(CommentReaction entity) => entity.IsDeleted ?? false;
        protected override void MarkDeleted(CommentReaction entity) => entity.IsDeleted = true;

        public async Task<ResultModel> GetAllCommentReactionsByCommentId(Guid commentId)
        {
            var commentReactions = await _commentReactionRepository.GetAll();
            var filtered = commentReactions
                .Where(cr => cr.CommentId == commentId && (cr.IsDeleted == null || cr.IsDeleted == false))
                .ToList();
            var commentReactionDtos = filtered.Select(cr => MapToDto(cr)).ToList();
            return new ResultModel { IsSuccess = true, Code = 200, Data = commentReactionDtos };
        }

        public Task<ResultModel> GetCommentReactionById(Guid id) => GetByIdAsync(id, cr => MapToDto(cr));

        public Task<ResultModel> CreateCommentReaction(CommentReactionCreateDto commentReactionCreateDto, string userId) =>
            CreateAsync(new CommentReaction
            {
                Id = Guid.NewGuid(),
                CommentId = commentReactionCreateDto.CommentId,
                ReactionType = commentReactionCreateDto.ReactionType,
                OwnerId = userId,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            });

        public Task<ResultModel> UpdateCommentReaction(Guid id, CommentReactionUpdateDto commentReactionUpdateDto, string userId, bool isAdmin) =>
            UpdateAsync(id, cr => cr.ReactionType = commentReactionUpdateDto.ReactionType, userId, isAdmin);

        public Task<ResultModel> DeleteCommentReaction(Guid id, string userId, bool isAdmin) =>
            DeleteAsync(id, userId, isAdmin);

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
