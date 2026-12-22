using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using BusinessObject.DTOs.CommentReaction;
using BusinessObject.Models;

namespace BusinessObject.Services.CommentReactionServices
{
    public interface ICommentReactionServices
    {
        Task<ResultModel> GetAllCommentReactionsByCommentId(Guid commentId);
        Task<ResultModel> GetCommentReactionById(Guid id);
        Task<ResultModel> CreateCommentReaction(CommentReactionCreateDto commentReactionCreateDto);
        Task<ResultModel> UpdateCommentReaction(Guid id, CommentReactionUpdateDto commentReactionUpdateDto);
        Task<ResultModel> DeleteCommentReaction(Guid id);
    }
} 