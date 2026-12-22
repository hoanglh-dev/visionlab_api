using BusinessObject.Models;
using BusinessObject.DTOs.Reply;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessObject.Services.ReplyServices
{
    public interface IReplyServices
    {
        Task<ResultModel> GetAllRepliesByCommentId(Guid commentId);
        Task<ResultModel> GetReplyById(Guid id);
        Task<ResultModel> CreateReply(ReplyCreateDto replyCreateDto);
        Task<ResultModel> UpdateReply(Guid id, ReplyUpdateDto replyUpdateDto);
        Task<ResultModel> DeleteReply(Guid id);
    }
}