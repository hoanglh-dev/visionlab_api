using BusinessObject.DTOs.Comment;
using BusinessObject.Helpers;
using BusinessObject.Models;
using BusinessObject.Services.SocialServices;

using DataAccess.Models;
using DataAccess.Repositories.CommentRepository;
using DataAccess.Repositories.NewsRepository;

namespace BusinessObject.Services.CommentServices
{
    public class CommentServices : SocialServiceBase<Comment>, ICommentServices
    {
        private readonly ICommentRepository _commentRepository;
        private readonly INewsRepository _newsRepository;

        public CommentServices(ICommentRepository commentRepository, INewsRepository newsRepository)
            : base(commentRepository)
        {
            _commentRepository = commentRepository;
            _newsRepository = newsRepository;
        }

        protected override string EntityName => "Comment";
        protected override string NotFoundMessage => "Comment not found";
        protected override Guid IdOf(Comment entity) => entity.Id;
        protected override string? OwnerOf(Comment entity) => entity.OwnerId;
        protected override bool IsDeleted(Comment entity) => entity.IsDeleted ?? false;
        protected override void MarkDeleted(Comment entity) => entity.IsDeleted = true;
        protected override Task OnCreated(Comment entity) => _newsRepository.AdjustCommentsCount(entity.NewsId, 1);
        protected override Task OnDeleted(Comment entity) => _newsRepository.AdjustCommentsCount(entity.NewsId, -1);

        public async Task<ResultModel> GetAllCommentsByNewsId(Guid newsId, int page = 1, int pageSize = 20)
        {
            var (currentPage, size, skip, take) = PageQuery.Normalize(page, pageSize);
            var (comments, total) = await _commentRepository.GetAllCommentsByNewsId(newsId, skip, take);
            var commentDtos = comments.Select(c => MapToDto(c)).ToList();
            return new ResultModel
            {
                IsSuccess = true,
                Code = 200,
                Data = new PagedResult<CommentDto>
                {
                    Items = commentDtos,
                    Page = currentPage,
                    PageSize = size,
                    Total = total
                }
            };
        }

        public Task<ResultModel> GetCommentById(Guid id) => GetByIdAsync(id, c => MapToDto(c));

        public Task<ResultModel> CreateComment(CommentCreateDto commentCreateDto, string userId, string authorName) =>
            CreateAsync(new Comment
            {
                Id = Guid.NewGuid(),
                NewsId = commentCreateDto.NewsId,
                AuthorName = authorName,
                Content = commentCreateDto.Content,
                OwnerId = userId,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            });

        public Task<ResultModel> UpdateComment(Guid id, CommentUpdateDto commentUpdateDto, string userId, bool isAdmin) =>
            UpdateAsync(id, c => c.Content = commentUpdateDto.Content, userId, isAdmin);

        public Task<ResultModel> DeleteComment(Guid id, string userId, bool isAdmin) =>
            DeleteAsync(id, userId, isAdmin);

        private CommentDto MapToDto(Comment comment)
        {
            return new CommentDto
            {
                Id = comment.Id,
                NewsId = comment.NewsId,
                AuthorName = comment.AuthorName,
                Content = comment.Content,
                IsDeleted = comment.IsDeleted,
                CreatedAt = comment.CreatedAt
            };
        }
    }
}
