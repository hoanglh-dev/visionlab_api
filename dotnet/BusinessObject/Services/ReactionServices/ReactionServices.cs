using BusinessObject.DTOs.Reaction;
using BusinessObject.Helpers;
using BusinessObject.Models;
using BusinessObject.Services.SocialServices;

using DataAccess.Models;
using DataAccess.Repositories.ReactionRepository;

namespace BusinessObject.Services.ReactionServices
{
    public class ReactionServices : SocialServiceBase<Reaction>, IReactionServices
    {
        private readonly IReactionRepository _reactionRepository;

        public ReactionServices(IReactionRepository reactionRepository) : base(reactionRepository)
        {
            _reactionRepository = reactionRepository;
        }

        protected override string EntityName => "Reaction";
        protected override string NotFoundMessage => "Reaction not found";
        protected override Guid IdOf(Reaction entity) => entity.Id;
        protected override string? OwnerOf(Reaction entity) => entity.OwnerId;
        protected override bool IsDeleted(Reaction entity) => entity.IsDeleted ?? false;
        protected override void MarkDeleted(Reaction entity) => entity.IsDeleted = true;

        public async Task<ResultModel> GetAllReactionsByNewsId(Guid newsId, int page = 1, int pageSize = 20)
        {
            var (currentPage, size, skip, take) = PageQuery.Normalize(page, pageSize);
            var (reactions, total) = await _reactionRepository.GetAllReactionsByNewsId(newsId, skip, take);
            var reactionDtos = reactions.Select(r => MapToDto(r)).ToList();
            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Data = new PagedResult<ReactionDto>
                {
                    Items = reactionDtos,
                    Page = currentPage,
                    PageSize = size,
                    Total = total
                }
            };
        }

        public Task<ResultModel> GetReactionById(Guid id) => GetByIdAsync(id, r => MapToDto(r));

        public Task<ResultModel> CreateReaction(ReactionCreateDto reactionCreateDto, string userId) =>
            CreateAsync(new Reaction
            {
                Id = Guid.NewGuid(),
                NewsId = reactionCreateDto.NewsId,
                ReactionType = reactionCreateDto.ReactionType,
                OwnerId = userId,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            });

        public Task<ResultModel> UpdateReaction(Guid id, ReactionUpdateDto reactionUpdateDto, string userId, bool isAdmin) =>
            UpdateAsync(id, r => r.ReactionType = reactionUpdateDto.ReactionType, userId, isAdmin);

        public Task<ResultModel> DeleteReaction(Guid id, string userId, bool isAdmin) =>
            DeleteAsync(id, userId, isAdmin);

        private ReactionDto MapToDto(Reaction reaction)
        {
            return new ReactionDto
            {
                Id = reaction.Id,
                NewsId = reaction.NewsId,
                ReactionType = reaction.ReactionType,
                IsDeleted = reaction.IsDeleted,
                CreatedAt = reaction.CreatedAt
            };
        }
    }
}
