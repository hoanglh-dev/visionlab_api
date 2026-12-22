
using BusinessObject.DTOs.Reply;
using BusinessObject.Helpers;
using BusinessObject.Models;

using DataAccess.Models;
using DataAccess.Repositories.ReplyRepository;

namespace BusinessObject.Services.ReplyServices
{
    public class ReplyServices : IReplyServices
    {
        private readonly IReplyRepository _replyRepository;
        public ReplyServices(IReplyRepository replyRepository)
        {
            _replyRepository = replyRepository;
        }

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

        public async Task<ResultModel> GetReplyById(Guid id)
        {
            var reply = await _replyRepository.Get(id);
            if (reply == null || (reply.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reply not found" };
            var replyDto = MapToDto(reply);
            return new ResultModel { IsSuccess = true, Code = 200, Data = replyDto };
        }

        public async Task<ResultModel> CreateReply(ReplyCreateDto replyCreateDto, string userId, string authorName)
        {
            var reply = new Reply
            {
                Id = Guid.NewGuid(),
                CommentId = replyCreateDto.CommentId,
                AuthorName = authorName,
                Content = replyCreateDto.Content,
                OwnerId = userId,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };
            await _replyRepository.Insert(reply);
            return new ResultModel { IsSuccess = true, Code = 201, Message = "Reply created", Data = reply.Id };
        }

        public async Task<ResultModel> UpdateReply(Guid id, ReplyUpdateDto replyUpdateDto, string userId, bool isAdmin)
        {
            var existing = await _replyRepository.Get(id);
            if (existing == null || (existing.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reply not found" };
            if (!Ownership.CanModify(existing.OwnerId, userId, isAdmin))
                return new ResultModel { IsSuccess = false, Code = 403, Message = "Forbidden" };
            existing.Content = replyUpdateDto.Content;
            await _replyRepository.Update(existing);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Reply updated" };
        }

        public async Task<ResultModel> DeleteReply(Guid id, string userId, bool isAdmin)
        {
            var reply = await _replyRepository.Get(id);
            if (reply == null || (reply.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reply not found" };
            if (!Ownership.CanModify(reply.OwnerId, userId, isAdmin))
                return new ResultModel { IsSuccess = false, Code = 403, Message = "Forbidden" };
            reply.IsDeleted = true;
            await _replyRepository.Update(reply);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Reply deleted" };
        }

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