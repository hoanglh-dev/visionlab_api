
using BusinessObject.DTOs.Reply;
using BusinessObject.Models;

namespace BusinessObject.Services.ReplyServices
{
    public interface IReplyServices
    {
        Task<ResultModel> GetAllRepliesByCommentId(Guid commentId, int page = 1, int pageSize = 20);
        Task<ResultModel> GetReplyById(Guid id);
        Task<ResultModel> CreateReply(ReplyCreateDto replyCreateDto, string userId, string authorName);
        Task<ResultModel> UpdateReply(Guid id, ReplyUpdateDto replyUpdateDto, string userId, bool isAdmin);
        Task<ResultModel> DeleteReply(Guid id, string userId, bool isAdmin);
    }
}