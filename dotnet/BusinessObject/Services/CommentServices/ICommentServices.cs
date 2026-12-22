using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using BusinessObject.DTOs.Comment;
using BusinessObject.Models;

namespace BusinessObject.Services.CommentServices
{
    public interface ICommentServices
    {
        Task<ResultModel> GetAllCommentsByNewsId(Guid newsId);
        Task<ResultModel> GetCommentById(Guid id);
        Task<ResultModel> CreateComment(CommentCreateDto commentCreateDto);
        Task<ResultModel> UpdateComment(Guid id, CommentUpdateDto commentUpdateDto);
        Task<ResultModel> DeleteComment(Guid id);
    }
}