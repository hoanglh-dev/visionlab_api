using System;
using System.Linq;
using System.Threading.Tasks;
using BusinessObject.DTOs.Search;
using BusinessObject.Models;
using DataAccess.Repository.MemberRepository;
using DataAccess.Repository.NewsRepository;
using DataAccess.Repository.PublicationRepository;

namespace BusinessObject.Services.SearchServices
{
    public class SearchServices : ISearchServices
    {
        private readonly IPublicationRepository _publicationRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly INewsRepository _newsRepository;

        public SearchServices(
            IPublicationRepository publicationRepository,
            IMemberRepository memberRepository,
            INewsRepository newsRepository)
        {
            _publicationRepository = publicationRepository;
            _memberRepository = memberRepository;
            _newsRepository = newsRepository;
        }

        public async Task<ResultModel> SearchAll(string keyword)
        {
            try
            {
                var result = new SearchResultDto();

                // Search publications
                var publications = await _publicationRepository.GetAllPublications(null, keyword);
                result.Publications = publications.Select(p => new PublicationSearchResult
                {
                    Id = p.Id,
                    Title = p.Title,
                    Authors = p.Authors,
                    Conference = p.Conference,
                    ConferenceYear = p.ConferenceYear,
                    PublicationTypeName = p.PublicationType?.TypeName,
                    PublishedDate = p.PublishedDate,
                    Keywords = p.Keywords.Select(k => k.KeywordName).ToList()
                }).ToList();

                // Search members
                var members = await _memberRepository.GetAllMembers(null, keyword);
                result.Members = members.Select(m => new MemberSearchResult
                {
                    Id = m.Id,
                    FullName = m.FullName,
                    Email = m.Email,
                    MemberType = m.MemberType,
                    ResearchInterests = m.ResearchInterests,
                    ProfileImageUrl = m.ProfileImageUrl,
                    Faculty = m.Faculty == null ? null : new FacultyDetails
                    {
                        Title = m.Faculty.Title,
                        Department = m.Faculty.Department,
                        University = m.Faculty.University,
                        Address = m.Faculty.Address,
                        Phone = m.Faculty.Phone,
                        Fax = m.Faculty.Fax,
                        ScholarProfileUrl = m.Faculty.ScholarProfileUrl
                    },
                    Student = m.Student == null ? null : new StudentDetails
                    {
                        StudentType = m.Student.StudentType,
                        Education = m.Student.Education,
                        CurrentUniversity = m.Student.CurrentUniversity,
                        Department = m.Student.Department
                    },
                    Alumnus = m.Alumnus == null ? null : new AlumnusDetails
                    {
                        GraduationType = m.Alumnus.GraduationType,
                        GraduationDate = m.Alumnus.GraduationDate?.ToDateTime(TimeOnly.MinValue),
                        CurrentAffiliation = m.Alumnus.CurrentAffiliation,
                        Education = m.Alumnus.Education
                    }
                }).ToList();

                // Search news
                var news = await _newsRepository.GetAllNews(null, keyword);
                result.News = news.Select(n => new NewsSearchResult
                {
                    Id = n.Id,
                    Title = n.Title,
                    Content = n.Content,
                    ShortDescription = n.ShortDescription,
                    AuthorId = n.AuthorId,
                    AuthorName = n.AuthorName,
                    PublishedDate = n.PublishedDate,
                    Category = n.Category,
                    EventDate = n.EventDate,
                    EventLocation = n.EventLocation,
                    ImageUrl = n.ImageUrl,
                    CommentsCount = n.CommentsCount,
                    CreatedAt = n.CreatedAt,
                    UpdatedAt = n.UpdatedAt,
                    Categories = n.Categories.Select(c => c.Name).ToList()
                }).ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Search completed successfully",
                    Data = result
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
    }
} 