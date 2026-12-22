using BusinessObject.DTOs.Reply;
using BusinessObject.Helpers;
using BusinessObject.Models;
using BusinessObject.Services.SocialServices;

using DataAccess.Models;
using DataAccess.Repositories.ReplyRepository;

namespace BusinessObject.Services.ReplyServices
{
    public class ReplyServices : SocialServiceBase<Reply>, IReplyServices
    {
        private readonly IReplyRepository _replyRepository;

        public ReplyServices(IReplyRepository replyRepository) : base(replyRepository)
        {
            _replyRepository = replyRepository;
        }

        protected override string EntityName => "Reply";
        protected override string NotFoundMessage => "Reply not found";
        protected override Guid IdOf(Reply entity) => entity.Id;
        protected override string? OwnerOf(Reply entity) => entity.OwnerId;
        protected override bool IsDeleted(Reply entity) => entity.IsDeleted ?? false;
        protected override void MarkDeleted(Reply entity) => entity.IsDeleted = true;

        public async Task<ResultModel> GetAllRepliesByCommentId(Guid commentId, int page = 1, int pageSize = 20)
        {
            var (currentPage, size, skip, take) = PageQuery.Normalize(page, pageSize);
            var (replies, total) = await _replyRepository.GetAllRepliesByCommentId(commentId, skip, take);
            var replyDtos = replies.Select(r => MapToDto(r)).ToList();
            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Data = new PagedResult<ReplyDto>
                {
                    Items = replyDtos,
                    Page = currentPage,
                    PageSize = size,
                    Total = total
                }
            };
        }

        public Task<ResultModel> GetReplyById(Guid id) => GetByIdAsync(id, r => MapToDto(r));

        public Task<ResultModel> CreateReply(ReplyCreateDto replyCreateDto, string userId, string authorName) =>
            CreateAsync(new Reply
            {
                Id = Guid.NewGuid(),
                CommentId = replyCreateDto.CommentId,
                AuthorName = authorName,
                Content = replyCreateDto.Content,
                OwnerId = userId,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            });

        public Task<ResultModel> UpdateReply(Guid id, ReplyUpdateDto replyUpdateDto, string userId, bool isAdmin) =>
            UpdateAsync(id, r => r.Content = replyUpdateDto.Content, userId, isAdmin);

        public Task<ResultModel> DeleteReply(Guid id, string userId, bool isAdmin) =>
            DeleteAsync(id, userId, isAdmin);

        private ReplyDto MapToDto(Reply reply)
        {
            return new ReplyDto
            {
                Id = reply.Id,
                CommentId = reply.CommentId,
                AuthorName = reply.AuthorName,
                Content = reply.Content,
                IsDeleted = reply.IsDeleted,
                CreatedAt = reply.CreatedAt
            };
        }
    }
}
