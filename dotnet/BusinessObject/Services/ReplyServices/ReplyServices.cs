using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using BusinessObject.DTOs.Reply;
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

        public async Task<ResultModel> GetAllRepliesByCommentId(Guid commentId)
        {
            var replies = await _replyRepository.GetAll();
            var filtered = replies.Where(r => r.CommentId == commentId && (r.IsDeleted == null || r.IsDeleted == false)).ToList();
            var replyDtos = filtered.Select(r => MapToDto(r)).ToList();
            return new ResultModel { IsSuccess = true, Code = 200, Data = replyDtos };
        }

        public async Task<ResultModel> GetReplyById(Guid id)
        {
            var reply = await _replyRepository.Get(id);
            if (reply == null || (reply.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reply not found" };
            var replyDto = MapToDto(reply);
            return new ResultModel { IsSuccess = true, Code = 200, Data = replyDto };
        }

        public async Task<ResultModel> CreateReply(ReplyCreateDto replyCreateDto)
        {
            var reply = new Reply
            {
                Id = Guid.NewGuid(),
                CommentId = replyCreateDto.CommentId,
                AuthorName = replyCreateDto.AuthorName,
                Content = replyCreateDto.Content,
                Token = replyCreateDto.Token,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };
            await _replyRepository.Insert(reply);
            return new ResultModel { IsSuccess = true, Code = 201, Message = "Reply created", Data = reply.Id };
        }

        public async Task<ResultModel> UpdateReply(Guid id, ReplyUpdateDto replyUpdateDto)
        {
            var existing = await _replyRepository.Get(id);
            if (existing == null || (existing.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reply not found" };
            existing.Content = replyUpdateDto.Content;
            existing.AuthorName = replyUpdateDto.AuthorName;
            existing.Token = replyUpdateDto.Token;
            await _replyRepository.Update(existing);
            return new ResultModel { IsSuccess = true, Code = 200, Message = "Reply updated" };
        }

        public async Task<ResultModel> DeleteReply(Guid id)
        {
            var reply = await _replyRepository.Get(id);
            if (reply == null || (reply.IsDeleted ?? false))
                return new ResultModel { IsSuccess = false, Code = 404, Message = "Reply not found" };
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
                Token = reply.Token,
                IsDeleted = reply.IsDeleted,
                CreatedAt = reply.CreatedAt
            };
        }
    }
}