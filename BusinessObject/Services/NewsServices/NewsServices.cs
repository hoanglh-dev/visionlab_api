using System;
using BusinessObject.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessObject.Models;
using BusinessObject.Services.NewsServices;
using DataAccess.Repository.NewsRepository;
using BusinessObject.DTOs.News;
using DataAccess.Models;
using DataAccess.Repository.MemberRepository;
using DataAccess.Repository.NewsCategoryRepository;
using BusinessObject.DTOs.NewsComment;
using BusinessObject.DTOs.Publication;
using BusinessObject.DTOs.Comment;
using BusinessObject.DTOs.Reply;
using BusinessObject.DTOs.Reaction;
using BusinessObject.DTOs.CommentReaction;

namespace BusinessObject.Services.NewsServices
{
    public class NewsServices : INewsServices
    {
        private readonly INewsRepository _newsRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly INewsCategoryRepository _newsCategoryRepository;

        public NewsServices(
            INewsRepository newsRepository,
            IMemberRepository memberRepository,
            INewsCategoryRepository newsCategoryRepository)
        {
            _newsRepository = newsRepository;
            _memberRepository = memberRepository;
            _newsCategoryRepository = newsCategoryRepository;
        }

        public async Task<ResultModel> CreateNews(NewsReqDto newsReqDto)
        {
            try
            {
                // Validate category if provided
                if (!string.IsNullOrEmpty(newsReqDto.Category))
                {
                    var category = await _newsCategoryRepository.GetCategoryByName(newsReqDto.Category);
                    if (category == null)
                    {
                        return new ResultModel
                        {
                            IsSuccess = false,
                            Code = 400,
                            Message = "The specified category does not exist"
                        };
                    }
                }

                var news = new News
                {
                    Title = newsReqDto.Title,
                    Slug = await GenerateUniqueSlugAsync(newsReqDto.Title),
                    Content = newsReqDto.Content,
                    ShortDescription = newsReqDto.ShortDescription,
                    Category = newsReqDto.Category,
                    PublishedDate = newsReqDto.PublishedDate,
                    AuthorName = newsReqDto.AuthorName,
                    AuthorId = newsReqDto.AuthorId,
                    EventDate = newsReqDto.EventDate,
                    EventLocation = newsReqDto.EventLocation,
                    ImageUrl = newsReqDto.ImageUrl,
                    CreatedAt = DateTime.Now,
                    CommentsCount = 0
                };

                var newsId = await _newsRepository.Insert(news);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 201,
                    Message = "News created successfully",
                    Data = news.Id
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> DeleteNews(Guid id)
        {
            try
            {
                var news = await _newsRepository.Get(id);
                if (news == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "News not found"
                    };
                }

                // Check if news has publications or other important relationships
                if (news.Publications.Any())
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "Cannot delete news as it is linked to publications"
                    };
                }

                await _newsRepository.Remove(news);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "News deleted successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetAllNews(string category, string keyword)
        {
            try
            {
                var news = await _newsRepository.GetAllNews(category, keyword);
                var newsDtos = news.Select(n => MapNewsToDto(n)).ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "News retrieved successfully",
                    Data = newsDtos
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetLatestNews(int count)
        {
            try
            {
                var news = await _newsRepository.GetLatestNews(count);
                var newsDtos = news.Select(n => MapNewsToDto(n)).ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Latest news retrieved successfully",
                    Data = newsDtos
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetNewsByAuthor(Guid authorId)
        {
            try
            {
                var author = await _memberRepository.Get(authorId);
                if (author == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Author not found"
                    };
                }

                var news = await _newsRepository.GetNewsByAuthor(authorId);
                var newsDtos = news.Select(n => MapNewsToDto(n)).ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "News by author retrieved successfully",
                    Data = newsDtos
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetNewsByCategory(string category)
        {
            try
            {
                if (string.IsNullOrEmpty(category))
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "Category cannot be empty"
                    };
                }

                var categoryEntity = await _newsCategoryRepository.GetCategoryByName(category);
                if (categoryEntity == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Category not found"
                    };
                }

                var news = await _newsRepository.GetNewsByCategory(category);
                var newsDtos = news.Select(n => MapNewsToDto(n)).ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "News by category retrieved successfully",
                    Data = newsDtos
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetNewsById(string idOrSlug)
        {
            try
            {
                var resolvedId = await ResolveNewsIdAsync(idOrSlug);
                var news = resolvedId.HasValue
                    ? await _newsRepository.GetNewsWithDetails(resolvedId.Value)
                    : null;
                if (news == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "News not found"
                    };
                }

                var newsDto = MapNewsToDetailDto(news);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "News retrieved successfully",
                    Data = newsDto
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> UpdateNews(Guid id, NewsReqDto newsReqDto)
        {
            try
            {
                var news = await _newsRepository.Get(id);
                if (news == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "News not found"
                    };
                }

                // Validate category if provided
                if (!string.IsNullOrEmpty(newsReqDto.Category))
                {
                    var category = await _newsCategoryRepository.GetCategoryByName(newsReqDto.Category);
                    if (category == null)
                    {
                        return new ResultModel
                        {
                            IsSuccess = false,
                            Code = 400,
                            Message = "The specified category does not exist"
                        };
                    }
                }

                news.Title = newsReqDto.Title;
                news.Content = newsReqDto.Content;
                news.ShortDescription = newsReqDto.ShortDescription;
                news.Category = newsReqDto.Category;
                news.PublishedDate = newsReqDto.PublishedDate;
                news.AuthorName = newsReqDto.AuthorName;
                news.AuthorId = newsReqDto.AuthorId;
                news.EventDate = newsReqDto.EventDate;
                news.EventLocation = newsReqDto.EventLocation;
                news.ImageUrl = newsReqDto.ImageUrl;
                news.UpdatedAt = DateTime.Now;

                await _newsRepository.Update(news);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "News updated successfully"
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResultModel> GetNewsDetailById(string idOrSlug)
        {
            try
            {
                var resolvedId = await ResolveNewsIdAsync(idOrSlug);
                var news = resolvedId.HasValue
                    ? await _newsRepository.GetNewsWithDetails(resolvedId.Value)
                    : null;
                if (news == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "News not found"
                    };
                }

                var newsDetailDto = MapNewsToDetailDto(news);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "News details retrieved successfully",
                    Data = newsDetailDto
                };
            }
            catch (Exception ex)
            {
                return new ResultModel
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = ex.Message
                };
            }
        }

        private NewsDetailDto MapNewsToDetailDto(News news)
        {
            return new NewsDetailDto
            {
                Id = news.Id,
                Slug = news.Slug,
                Title = news.Title,
                Content = news.Content,
                ShortDescription = news.ShortDescription,
                AuthorId = news.AuthorId,
                AuthorName = news.AuthorName,
                PublishedDate = news.PublishedDate,
                Category = news.Category,
                EventDate = news.EventDate,
                EventLocation = news.EventLocation,
                ImageUrl = news.ImageUrl,
                CreatedAt = news.CreatedAt,
                UpdatedAt = news.UpdatedAt,
                Author = news.Author != null ? new AuthorDetailDto
                {
                    Id = news.Author.Id,
                    FullName = news.Author.FullName,
                    Email = news.Author.Email,
                    ResearchInterests = news.Author.ResearchInterests,
                    ProfilePictureUrl = news.Author.ProfileImageUrl
                } : null,
                Comments = news.Comments?.Select(c => new CommentDto
                {
                    Id = c.Id,
                    NewsId = c.NewsId,
                    AuthorName = c.AuthorName,
                    Token = c.Token,
                    Content = c.Content,
                    CreatedAt = c.CreatedAt
                }).ToList() ?? new List<CommentDto>(),

                Replies = news.Comments?.Where(c => !(c.IsDeleted ?? false))
                    .SelectMany(c => c.Replies?.Where(r => !(r.IsDeleted ?? false))
                        .Select(r => new ReplyDto
                        {
                            Id = r.Id,
                            CommentId = r.CommentId,
                            AuthorName = r.AuthorName,
                            Content = r.Content,
                            Token = r.Token,
                            IsDeleted = r.IsDeleted,
                            CreatedAt = r.CreatedAt
                        }) ?? Enumerable.Empty<ReplyDto>())
                    .ToList() ?? new List<ReplyDto>(),

                Reactions = news.Reactions?.Where(r => !(r.IsDeleted ?? false))
                    .Select(r => new ReactionDto
                    {
                        Id = r.Id,
                        NewsId = r.NewsId,
                        ReactionType = r.ReactionType,
                        Token = r.Token,
                        IsDeleted = r.IsDeleted,
                        CreatedAt = r.CreatedAt
                    }).ToList() ?? new List<ReactionDto>(),

                CommentReactions = news.Comments?.Where(c => !(c.IsDeleted ?? false))
                    .SelectMany(c => c.CommentReactions?.Where(cr => !(cr.IsDeleted ?? false))
                        .Select(cr => new CommentReactionDto
                        {
                            Id = cr.Id,
                            CommentId = cr.CommentId,
                            ReactionType = cr.ReactionType,
                            Token = cr.Token,
                            IsDeleted = cr.IsDeleted,
                            CreatedAt = cr.CreatedAt
                        }) ?? Enumerable.Empty<CommentReactionDto>())
                    .ToList() ?? new List<CommentReactionDto>(),

                Categories = news.Categories?.Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Slug = c.Slug,
                    Description = c.Description
                }).ToList() ?? new List<CategoryDto>(),

                Publications = news.Publications?.Select(p => new PublicationDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Authors = p.Authors,
                    Abstract = p.Abstract,
                    Conference = p.Conference,
                    ConferenceFullName = p.ConferenceFullName,
                    ConferenceYear = p.ConferenceYear,
                    PublishedDate = p.PublishedDate,
                    PaperUrl = p.PaperUrl,
                    CodeUrl = p.CodeUrl
                }).ToList() ?? new List<PublicationDto>()
            };
        }

        private NewsResDto MapNewsToDto(News news)
        {
            return new NewsResDto
            {
                Id = news.Id,
                Slug = news.Slug,
                Title = news.Title,
                Content = news.Content,
                ShortDescription = news.ShortDescription,
                AuthorId = news.AuthorId,
                AuthorName = news.AuthorName,
                PublishedDate = news.PublishedDate,
                Category = news.Category,
                EventDate = news.EventDate,
                EventLocation = news.EventLocation,
                ImageUrl = news.ImageUrl,
                CommentsCount = news.CommentsCount,
                CreatedAt = news.CreatedAt,
                UpdatedAt = news.UpdatedAt
            };
        }

        private async Task<Guid?> ResolveNewsIdAsync(string idOrSlug)
        {
            if (Guid.TryParse(idOrSlug, out var id))
            {
                return id;
            }

            var entity = await _newsRepository.GetBySlug(idOrSlug);
            return entity?.Id;
        }

        private async Task<string> GenerateUniqueSlugAsync(string title)
        {
            var baseSlug = SlugHelper.Generate(title);
            var slug = baseSlug;
            var suffix = 2;

            while (await _newsRepository.GetBySlug(slug) != null)
            {
                slug = $"{baseSlug}-{suffix++}";
            }

            return slug;
        }
    }
}