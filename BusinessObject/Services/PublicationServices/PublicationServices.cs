using System;
using BusinessObject.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessObject.DTOs.Publication;
using BusinessObject.Models;
using DataAccess.Models;
using DataAccess.Repository.MemberRepository;
using DataAccess.Repository.PublicationRepository;
using DataAccess.Repository.PublicationTypeRepository;

namespace BusinessObject.Services.PublicationServices
{
    public class PublicationServices : IPublicationServices
    {
        private readonly IPublicationRepository _publicationRepository;
        private readonly IPublicationTypeRepository _publicationTypeRepository;
        private readonly IMemberRepository _memberRepository;

        public PublicationServices(
            IPublicationRepository publicationRepository,
            IPublicationTypeRepository publicationTypeRepository,
            IMemberRepository memberRepository)
        {
            _publicationRepository = publicationRepository;
            _publicationTypeRepository = publicationTypeRepository;
            _memberRepository = memberRepository;
        }

        public async Task<ResultModel> CreatePublication(PublicationCreateDto publicationDto)
        {
            try
            {
                var publicationType = await _publicationTypeRepository.Get(publicationDto.PublicationTypeId);
                if (publicationType == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "Publication type not found"
                    };
                }

                var publication = new Publication
                {
                    Code = publicationDto.Code,
                    Doi = publicationDto.Doi,
                    Title = publicationDto.Title,
                    Slug = await GenerateUniqueSlugAsync(publicationDto.Title),
                    Authors = publicationDto.Authors,
                    Conference = publicationDto.Conference,
                    ConferenceFullName = publicationDto.ConferenceFullName,
                    ConferenceYear = publicationDto.ConferenceYear,
                    PublicationTypeId = publicationDto.PublicationTypeId,
                    PublishedDate = publicationDto.PublishedDate,
                    Abstract = publicationDto.Abstract,
                    PaperUrl = publicationDto.PaperUrl,
                    CodeUrl = publicationDto.CodeUrl,
                    NewsId = publicationDto.NewsId,
                    CreatedAt = DateTime.Now
                };

                var publicationId = await _publicationRepository.Insert(publication);

                // Add keywords
                if (publicationDto.Keywords != null && publicationDto.Keywords.Any())
                {
                    // Get unique keywords from input
                    var uniqueKeywords = publicationDto.Keywords
                        .Select(k => k.ToLower())
                        .Distinct()
                        .ToList();

                    // Get existing keywords from database
                    var existingKeywords = await _publicationRepository.GetAllKeywords(publication.Id);
                    var existingKeywordsLower = existingKeywords.Select(k => k.ToLower()).ToList();

                    // Remove keywords that are no longer needed
                    var keywordsToRemove = publication.Keywords
                        .Where(k => !uniqueKeywords.Contains(k.KeywordName.ToLower()))
                        .ToList();

                    foreach (var keyword in keywordsToRemove)
                    {
                        publication.Keywords.Remove(keyword);
                    }

                    // Add new keywords
                    foreach (var keywordName in uniqueKeywords)
                    {
                        if (!existingKeywordsLower.Contains(keywordName))
                        {
                            var existingKeyword = await _publicationRepository.GetKeywordByName(keywordName);
                            if (existingKeyword != null)
                            {
                                publication.Keywords.Add(existingKeyword);
                            }
                            else
                            {
                                var keyword = new PublicationKeyword
                                {
                                    KeywordName = keywordName,
                                    CreatedAt = DateTime.Now
                                };
                                publication.Keywords.Add(keyword);
                            }
                        }
                    }

                    await _publicationRepository.Update(publication);
                }

                // Add author relations
                if (publicationDto.AuthorDetails != null && publicationDto.AuthorDetails.Any())
                {
                    var authorRelations = new List<PublicationAuthorRelation>();

                    foreach (var authorDetail in publicationDto.AuthorDetails)
                    {
                        var member = await _memberRepository.Get(authorDetail.MemberId);
                        if (member == null)
                        {
                            continue;
                        }

                        var authorRelation = new PublicationAuthorRelation
                        {
                            PublicationId = publication.Id,
                            MemberId = authorDetail.MemberId,
                            AuthorOrder = authorDetail.AuthorOrder,
                            IsCorrespondingAuthor = authorDetail.IsCorrespondingAuthor,
                            IsEqualContribution = authorDetail.IsEqualContribution
                        };

                        authorRelations.Add(authorRelation);
                    }

                    if (authorRelations.Any())
                    {
                        publication.PublicationAuthorRelations = authorRelations;
                        await _publicationRepository.Update(publication);
                    }
                }

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 201,
                    Message = "Publication created successfully",
                    Data = publication.Id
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

        public async Task<ResultModel> DeletePublication(Guid id)
        {
            try
            {
                var publication = await _publicationRepository.Get(id);
                if (publication == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Publication not found"
                    };
                }

                await _publicationRepository.Remove(publication);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Publication deleted successfully"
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

        public async Task<ResultModel> GetAllPublications(string publicationTypeName, string keyword, int? year = null)
        {
            try
            {
                var publications = await _publicationRepository.GetAllPublications(publicationTypeName, keyword);
                var publicationDtos = MapPublicationsToDto(publications);

                // Filter by year if specified
                if (year.HasValue)
                {
                    publicationDtos = publicationDtos
                        .Where(p => p.PublishedDate?.Year == year.Value)
                        .ToList();
                }

                // Define the order of publication types
                var publicationTypeOrder = new Dictionary<string, int>
                {
                    { "International journal", 1 },
                    { "International conferences", 2 },
                    { "Domestic journal", 3 },
                    { "Domestic conferences", 4 }
                };

                // First group by year using PublishedDate
                var groupedByYear = publicationDtos
                    .GroupBy(p => p.PublishedDate?.Year ?? -1)
                    .OrderByDescending(g => g.Key)
                    .ToDictionary(
                        g => g.Key,
                        g => g.ToList()
                    );

                // Then for each year, group by publication type
                var finalResult = new Dictionary<int, Dictionary<string, List<PublicationDto>>>();

                foreach (var yearGroup in groupedByYear)
                {
                    var yearPublications = yearGroup.Value;
                    var groupedByType = yearPublications
                        .GroupBy(p => p.PublicationTypeName ?? "Other")
                        .ToDictionary(
                            g => g.Key,
                            g => g.OrderBy(p => p.Title).ToList()
                        );

                    // Create ordered result for this year
                    var orderedTypes = new Dictionary<string, List<PublicationDto>>();

                    // Add publication types in specified order
                    foreach (var type in publicationTypeOrder.Keys)
                    {
                        if (groupedByType.ContainsKey(type))
                        {
                            orderedTypes[type] = groupedByType[type];
                        }
                    }

                    // Add any remaining publication types
                    foreach (var type in groupedByType.Keys)
                    {
                        if (!orderedTypes.ContainsKey(type))
                        {
                            orderedTypes[type] = groupedByType[type];
                        }
                    }

                    finalResult[yearGroup.Key] = orderedTypes;
                }

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Publications retrieved successfully",
                    Data = finalResult.OrderByDescending(p => p.Key)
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

        public async Task<ResultModel> GetRecentPublications(int limit)
        {
            try
            {
                if (limit <= 0) limit = 3;
                if (limit > 20) limit = 20;

                var publications = await _publicationRepository.GetAllPublications(null, null);
                var ordered = MapPublicationsToDto(publications)
                    .OrderByDescending(p => p.PublishedDate)
                    .ThenBy(p => p.Title)
                    .ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Recent publications retrieved successfully",
                    Data = new
                    {
                        total = ordered.Count,
                        items = ordered.Take(limit).ToList()
                    }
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

        public async Task<ResultModel> GetPublicationById(string idOrSlug)
        {
            try
            {
                var publicationId = Guid.TryParse(idOrSlug, out var parsedId)
                    ? parsedId
                    : (await _publicationRepository.GetBySlug(idOrSlug))?.Id;
                var publication = publicationId.HasValue
                    ? await _publicationRepository.GetPublicationById(publicationId.Value)
                    : null;
                if (publication == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Publication not found"
                    };
                }

                var publicationDetail = new PublicationDetailDto
                {
                    Id = publication.Id,
                    Slug = publication.Slug,
                    Title = publication.Title,
                    Authors = publication.Authors,
                    Conference = publication.Conference,
                    ConferenceFullName = publication.ConferenceFullName,
                    ConferenceYear = publication.ConferenceYear,
                    PublicationTypeName = publication.PublicationType?.TypeName,
                    PublishedDate = publication.PublishedDate,
                    Abstract = publication.Abstract,
                    Doi = publication.Doi ?? publication.Code,
                    URL = publication.PaperUrl,
                    Keywords = publication.Keywords.Select(k => k.KeywordName).ToList(),
                    AuthorsDetail = publication.PublicationAuthorRelations.Select(par => new PublicationAuthorDetailDto
                    {
                        MemberId = par.Member.Id,
                        FullName = par.Member.FullName,
                        Email = par.Member.Email,
                        MemberType = par.Member.MemberType,
                        ProfileImageUrl = par.Member.ProfileImageUrl,
                        AuthorOrder = par.AuthorOrder,
                        IsCorrespondingAuthor = par.IsCorrespondingAuthor ?? false,
                        IsEqualContribution = par.IsEqualContribution ?? false,
                        Faculty = par.Member.Faculty == null ? null : new FacultyDetailsDto
                        {
                            Title = par.Member.Faculty.Title,
                            Department = par.Member.Faculty.Department,
                            University = par.Member.Faculty.University,
                            Address = par.Member.Faculty.Address,
                            Phone = par.Member.Faculty.Phone,
                            Fax = par.Member.Faculty.Fax,
                            ScholarProfileUrl = par.Member.Faculty.ScholarProfileUrl
                        },
                        Student = par.Member.Student == null ? null : new StudentDetailsDto
                        {
                            StudentType = par.Member.Student.StudentType,
                            Education = par.Member.Student.Education,
                            CurrentUniversity = par.Member.Student.CurrentUniversity,
                            Department = par.Member.Student.Department
                        },
                        Alumnus = par.Member.Alumnus == null ? null : new AlumnusDetailsDto
                        {
                            GraduationType = par.Member.Alumnus.GraduationType,
                            GraduationDate = par.Member.Alumnus.GraduationDate?.ToDateTime(TimeOnly.MinValue),
                            CurrentAffiliation = par.Member.Alumnus.CurrentAffiliation,
                            Education = par.Member.Alumnus.Education
                        }
                    }).ToList(),
                    CreatedAt = publication.CreatedAt?.ToLocalTime() ?? DateTime.Now,
                    UpdatedAt = publication.UpdatedAt?.ToLocalTime()
                };

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Get publication successfully",
                    Data = publicationDetail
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

        public async Task<ResultModel> GetPublicationsByAuthor(Guid memberId)
        {
            try
            {
                var member = await _memberRepository.Get(memberId);
                if (member == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Member not found"
                    };
                }

                var publications = await _publicationRepository.GetPublicationsByAuthor(memberId);
                var publicationDtos = MapPublicationsToDto(publications);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Publications retrieved successfully",
                    Data = publicationDtos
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

        public async Task<ResultModel> GetPublicationsByKeyword(string keyword)
        {
            try
            {
                var publications = await _publicationRepository.GetPublicationsByKeyword(keyword);
                var publicationDtos = MapPublicationsToDto(publications);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Publications retrieved successfully",
                    Data = publicationDtos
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

        public async Task<ResultModel> GetPublicationsByType(Guid typeId)
        {
            try
            {
                var publicationType = await _publicationTypeRepository.Get(typeId);
                if (publicationType == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Publication type not found"
                    };
                }

                var publications = await _publicationRepository.GetPublicationsByType(typeId);
                var publicationDtos = MapPublicationsToDto(publications);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Publications retrieved successfully",
                    Data = publicationDtos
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

        public async Task<ResultModel> UpdatePublication(Guid id, PublicationUpdateDto publicationDto)
        {
            try
            {
                var publication = await _publicationRepository.Get(id);
                if (publication == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Publication not found"
                    };
                }

                var publicationType = await _publicationTypeRepository.Get(publicationDto.PublicationTypeId);
                if (publicationType == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "Publication type not found"
                    };
                }

                // Update publication properties
                publication.Code = publicationDto.Code;
                publication.Doi = publicationDto.Doi ?? publication.Doi;
                publication.Title = publicationDto.Title;
                publication.Authors = publicationDto.Authors;
                publication.Conference = publicationDto.Conference;
                publication.ConferenceFullName = publicationDto.ConferenceFullName;
                publication.ConferenceYear = publicationDto.ConferenceYear;
                publication.PublicationTypeId = publicationDto.PublicationTypeId;
                publication.PublishedDate = publicationDto.PublishedDate;
                publication.Abstract = publicationDto.Abstract;
                publication.PaperUrl = publicationDto.PaperUrl;
                publication.CodeUrl = publicationDto.CodeUrl;
                publication.NewsId = publicationDto.NewsId;
                publication.UpdatedAt = DateTime.Now;

                await _publicationRepository.Update(publication);

                // Update keywords - remove existing and add new
                if (publicationDto.Keywords != null)
                {
                    // Get unique keywords from input
                    var uniqueKeywords = publicationDto.Keywords
                        .Select(k => k.ToLower())
                        .Distinct()
                        .ToList();

                    // Get existing keywords from database
                    var existingKeywords = await _publicationRepository.GetAllKeywords(publication.Id);
                    var existingKeywordsLower = existingKeywords.Select(k => k.ToLower()).ToList();

                    // Remove keywords that are no longer needed
                    var keywordsToRemove = publication.Keywords
                        .Where(k => !uniqueKeywords.Contains(k.KeywordName.ToLower()))
                        .ToList();

                    foreach (var keyword in keywordsToRemove)
                    {
                        publication.Keywords.Remove(keyword);
                    }

                    // Add new keywords
                    foreach (var keywordName in uniqueKeywords)
                    {
                        if (!existingKeywordsLower.Contains(keywordName))
                        {
                            var existingKeyword = await _publicationRepository.GetKeywordByName(keywordName);
                            if (existingKeyword != null)
                            {
                                publication.Keywords.Add(existingKeyword);
                            }
                            else
                            {
                                var keyword = new PublicationKeyword
                                {
                                    KeywordName = keywordName,
                                    CreatedAt = DateTime.Now
                                };
                                publication.Keywords.Add(keyword);
                            }
                        }
                    }

                    await _publicationRepository.Update(publication);
                }

                // Update author relations
                if (publicationDto.AuthorDetails != null && publicationDto.AuthorDetails.Any())
                {
                    // Xóa tất cả các quan hệ tác giả hiện có
                    var existingRelations = await _publicationRepository.GetAuthorRelationsByPublicationId(id);
                    foreach (var relation in existingRelations)
                    {
                        await _publicationRepository.RemoveAuthorRelation(relation);
                    }

                    // Thêm mới các quan hệ tác giả
                    foreach (var authorDetail in publicationDto.AuthorDetails)
                    {
                        var member = await _memberRepository.Get(authorDetail.MemberId);
                        if (member == null)
                        {
                            continue;
                        }

                        var authorRelation = new PublicationAuthorRelation
                        {
                            PublicationId = publication.Id,
                            MemberId = authorDetail.MemberId,
                            AuthorOrder = authorDetail.AuthorOrder,
                            IsCorrespondingAuthor = authorDetail.IsCorrespondingAuthor,
                            IsEqualContribution = authorDetail.IsEqualContribution
                        };

                        await _publicationRepository.AddAuthorRelation(authorRelation);
                    }
                }

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Publication updated successfully"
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

        private PublicationDto MapPublicationToDto(Publication publication)
        {
            var publicationDto = new PublicationDto
            {
                Id = publication.Id,
                Slug = publication.Slug,
                Code = publication.Code,
                Doi = publication.Doi,
                Title = publication.Title,
                Authors = publication.Authors,
                Conference = publication.Conference,
                ConferenceFullName = publication.ConferenceFullName,
                ConferenceYear = publication.ConferenceYear,
                PublicationTypeId = publication.PublicationTypeId,
                PublicationTypeName = publication.PublicationType?.TypeName ?? "Unknown",
                PublishedDate = publication.PublishedDate,
                Abstract = publication.Abstract,
                PaperUrl = publication.PaperUrl,
                CodeUrl = publication.CodeUrl,
                NewsId = publication.NewsId,
                CreatedAt = publication.CreatedAt,
                UpdatedAt = publication.UpdatedAt,
                Keywords = publication.Keywords.Select(k => k.KeywordName).ToList(),
                AuthorDetails = publication.PublicationAuthorRelations
                    .Select(par => new PublicationAuthorDto
                    {
                        MemberId = par.MemberId,
                        FullName = par.Member?.FullName ?? "Unknown",
                        Email = par.Member?.Email,
                        AuthorOrder = par.AuthorOrder,
                        IsCorrespondingAuthor = par.IsCorrespondingAuthor,
                        IsEqualContribution = par.IsEqualContribution
                    })
                    .OrderBy(a => a.AuthorOrder)
                    .ToList()
            };

            return publicationDto;
        }

        private List<PublicationDto> MapPublicationsToDto(List<Publication> publications)
        {
            return publications.Select(p => MapPublicationToDto(p)).ToList();
        }

        private async Task<string> GenerateUniqueSlugAsync(string title)
        {
            var baseSlug = SlugHelper.Generate(title);
            var slug = baseSlug;
            var suffix = 2;

            while (await _publicationRepository.GetBySlug(slug) != null)
            {
                slug = $"{baseSlug}-{suffix++}";
            }

            return slug;
        }
    }
}