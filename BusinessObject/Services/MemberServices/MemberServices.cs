using System;
using BusinessObject.Helpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BusinessObject.DTOs.Member;
using BusinessObject.Models;
using DataAccess.Models;
using DataAccess.Repository.MemberRepository;

namespace BusinessObject.Services.MemberServices
{
    public class MemberServices : IMemberServices
    {
        private readonly IMemberRepository _memberRepository;

        public MemberServices(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<ResultModel> CreateMember(MemberCreateDto memberDto)
        {
            try
            {
                // Check if email already exists
                if (!string.IsNullOrEmpty(memberDto.Email))
                {
                    var existingMember = await _memberRepository.GetMemberByEmail(memberDto.Email);
                    if (existingMember != null)
                    {
                        return new ResultModel
                        {
                            IsSuccess = false,
                            Code = 400,
                            Message = "A member with this email already exists"
                        };
                    }
                }

                var member = new Member
                {
                    FullName = memberDto.FullName,
                    Slug = await GenerateUniqueSlugAsync(memberDto.FullName),
                    Email = memberDto.Email,
                    MemberType = memberDto.MemberType,
                    ResearchInterests = memberDto.ResearchInterests,
                    ProfileImageUrl = memberDto.ProfileImageUrl,
                    CreatedAt = DateTime.Now
                };

                if (memberDto.MemberType != "Other")
                {
                    switch (memberDto.MemberType)
                    {
                        case "Faculty":
                            if (memberDto.FacultyDetails == null)
                            {
                                return new ResultModel
                                {
                                    IsSuccess = false,
                                    Code = 400,
                                    Message = "Faculty details are required for Faculty members"
                                };
                            }
                            member.Faculty = new Faculty
                            {
                                Title = memberDto.FacultyDetails.Title,
                                Department = memberDto.FacultyDetails.Department,
                                University = memberDto.FacultyDetails.University,
                                Address = memberDto.FacultyDetails.Address,
                                Phone = memberDto.FacultyDetails.Phone,
                                Fax = memberDto.FacultyDetails.Fax,
                                ScholarProfileUrl = memberDto.FacultyDetails.ScholarProfileUrl
                            };
                            break;

                        case "Student":
                            if (memberDto.StudentDetails == null)
                            {
                                return new ResultModel
                                {
                                    IsSuccess = false,
                                    Code = 400,
                                    Message = "Student details are required for Student members"
                                };
                            }
                            member.Student = new Student
                            {
                                StudentType = memberDto.StudentDetails.StudentType,
                                Education = memberDto.StudentDetails.Education,
                                CurrentUniversity = memberDto.StudentDetails.CurrentUniversity,
                                Department = memberDto.StudentDetails.Department
                            };
                            break;

                        case "Alumni":
                            if (memberDto.AlumnusDetails == null)
                            {
                                return new ResultModel
                                {
                                    IsSuccess = false,
                                    Code = 400,
                                    Message = "Alumnus details are required for Alumni members"
                                };
                            }
                            member.Alumnus = new Alumnus
                            {
                                GraduationType = memberDto.AlumnusDetails.GraduationType,
                                GraduationDate = memberDto.AlumnusDetails.GraduationDate,
                                CurrentAffiliation = memberDto.AlumnusDetails.CurrentAffiliation,
                                Education = memberDto.AlumnusDetails.Education
                            };
                            break;
                    }
                }

                var memberId = await _memberRepository.Insert(member);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 201,
                    Message = "Member created successfully",
                    Data = memberId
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

        public async Task<ResultModel> DeleteMember(Guid id)
        {
            try
            {
                var member = await _memberRepository.Get(id);
                if (member == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Member not found"
                    };
                }

                // Check if member has publications, news, or other related data
                if (member.PublicationAuthorRelations.Any() || member.News.Any())
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "Cannot delete member as they are linked to publications or news"
                    };
                }

                await _memberRepository.Remove(member);

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Member deleted successfully"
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

        public async Task<ResultModel> GetAllMembers(string memberType = null, string keyword = null)
        {
            try
            {
                var members = await _memberRepository.GetAllMembers(memberType, keyword);
                var memberDtos = members.Select(m => MapMemberToDto(m)).ToList();

                // If memberType is Student, group by student type
                if (memberType == "Student")
                {
                    var studentTypeOrder = new Dictionary<string, int>
                    {
                        { "PostDoc", 1 },
                        { "Ph.D. Courses", 2 },
                        { "M.S. Courses", 3 },
                        { "Bachelor Courses", 4 }
                    };

                    var groupedStudents = memberDtos
                        .GroupBy(m => m.StudentDetails?.StudentType ?? "Other")
                        .ToDictionary(
                            g => g.Key,
                            g => g.OrderBy(m => m.FullName).ToList()
                        );

                    // Create ordered result
                    var orderedResult = new Dictionary<string, List<MemberDto>>();

                    // Add student types in specified order
                    foreach (var type in studentTypeOrder.Keys)
                    {
                        if (groupedStudents.ContainsKey(type))
                        {
                            orderedResult[type] = groupedStudents[type];
                        }
                    }

                    // Add any remaining student types
                    foreach (var type in groupedStudents.Keys)
                    {
                        if (!orderedResult.ContainsKey(type))
                        {
                            orderedResult[type] = groupedStudents[type];
                        }
                    }

                    return new ResultModel
                    {
                        IsSuccess = true,
                        Code = 200,
                        Message = "Members retrieved successfully",
                        Data = orderedResult
                    };
                }
                // If memberType is Alumni, group by graduation year
                else if (memberType == "Alumni")
                {
                    var groupedAlumni = memberDtos
                        .Where(m => m.AlumnusDetails?.GraduationDate != null)
                        .GroupBy(m => m.AlumnusDetails.GraduationDate.Value.Year)
                        .OrderByDescending(g => g.Key)
                        .ToDictionary(
                            g => g.Key,
                            g => g.OrderBy(m => m.FullName).ToList()
                        );

                    // Add alumni without graduation date at the end
                    var alumniWithoutDate = memberDtos
                        .Where(m => m.AlumnusDetails?.GraduationDate == null)
                        .OrderBy(m => m.FullName)
                        .ToList();

                    if (alumniWithoutDate.Any())
                    {
                        groupedAlumni[-1] = alumniWithoutDate;
                    }

                    return new ResultModel
                    {
                        IsSuccess = true,
                        Code = 200,
                        Message = "Members retrieved successfully",
                        Data = groupedAlumni
                    };
                }

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Members retrieved successfully",
                    Data = memberDtos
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

        public async Task<ResultModel> GetMemberById(string idOrSlug)
        {
            try
            {
                var memberId = Guid.TryParse(idOrSlug, out var parsedId)
                    ? parsedId
                    : (await _memberRepository.GetBySlug(idOrSlug))?.Id;
                var member = memberId.HasValue
                    ? await _memberRepository.GetMemberById(memberId.Value)
                    : null;
                if (member == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Member not found"
                    };
                }

                var memberDetail = new MemberDetailDto
                {
                    Id = member.Id,
                    Slug = member.Slug,
                    FullName = member.FullName,
                    Email = member.Email,
                    MemberType = member.MemberType,
                    ResearchInterests = member.ResearchInterests,
                    ProfileImageUrl = member.ProfileImageUrl,
                    CreatedAt = member.CreatedAt,
                    UpdatedAt = member.UpdatedAt,
                    Faculty = member.Faculty == null ? null : new FacultyDetailsDto
                    {
                        Title = member.Faculty.Title,
                        Department = member.Faculty.Department,
                        University = member.Faculty.University,
                        Address = member.Faculty.Address,
                        Phone = member.Faculty.Phone,
                        Fax = member.Faculty.Fax,
                        ScholarProfileUrl = member.Faculty.ScholarProfileUrl
                    },
                    Student = member.Student == null ? null : new StudentDetailsDto
                    {
                        StudentType = member.Student.StudentType,
                        Education = member.Student.Education,
                        CurrentUniversity = member.Student.CurrentUniversity,
                        Department = member.Student.Department
                    },
                    Alumnus = member.Alumnus == null ? null : new AlumnusDetailsDto
                    {
                        GraduationType = member.Alumnus.GraduationType,
                        GraduationDate = member.Alumnus.GraduationDate?.ToDateTime(TimeOnly.MinValue),
                        CurrentAffiliation = member.Alumnus.CurrentAffiliation,
                        Education = member.Alumnus.Education
                    },
                    Publications = member.PublicationAuthorRelations.Select(par => new PublicationAuthorDto
                    {
                        Id = par.Publication.Id,
                        Title = par.Publication.Title,
                        Authors = par.Publication.Authors,
                        Conference = par.Publication.Conference,
                        ConferenceYear = par.Publication.ConferenceYear,
                        PublicationTypeName = par.Publication.PublicationType?.TypeName,
                        PublishedDate = par.Publication.PublishedDate?.ToDateTime(TimeOnly.MinValue),
                        AuthorOrder = par.AuthorOrder,
                        IsCorrespondingAuthor = par.IsCorrespondingAuthor.GetValueOrDefault(),
                        IsEqualContribution = par.IsEqualContribution.GetValueOrDefault(),
                        Keywords = par.Publication.Keywords.Select(k => k.KeywordName).ToList()
                    }).ToList(),
                    News = member.News.Select(n => new NewsDto
                    {
                        Id = n.Id,
                        Title = n.Title,
                        ShortDescription = n.ShortDescription,
                        PublishedDate = n.PublishedDate,
                        Category = n.Category,
                        ImageUrl = n.ImageUrl
                    }).ToList()
                };

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Get member successfully",
                    Data = memberDetail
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

        public async Task<ResultModel> GetMembersByType(string memberType)
        {
            try
            {
                // Validate member type
                if (memberType != "Student" && memberType != "Faculty" && memberType != "Alumni")
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "Invalid member type. Must be Student, Faculty, or Alumni"
                    };
                }

                var members = await _memberRepository.GetMembersByType(memberType);
                var memberDtos = members.Select(m => MapMemberToDto(m)).ToList();

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Members retrieved successfully",
                    Data = memberDtos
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

        public async Task<ResultModel> UpdateMember(Guid id, MemberUpdateDto memberDto)
        {
            try
            {
                var member = await _memberRepository.GetMemberById(id);
                if (member == null)
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 404,
                        Message = "Member not found"
                    };
                }

                // Check if email is changed and if it already exists
                if (!string.IsNullOrEmpty(memberDto.Email) && member.Email != memberDto.Email)
                {
                    var existingMember = await _memberRepository.GetMemberByEmail(memberDto.Email);
                    if (existingMember != null && existingMember.Id != id)
                    {
                        return new ResultModel
                        {
                            IsSuccess = false,
                            Code = 400,
                            Message = "A member with this email already exists"
                        };
                    }
                }

                // Validate member type
                if (memberDto.MemberType != "Student" && memberDto.MemberType != "Faculty" && memberDto.MemberType != "Alumni")
                {
                    return new ResultModel
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = "Invalid member type. Must be Student, Faculty, or Alumni"
                    };
                }

                // Check if member type has changed
                bool memberTypeChanged = member.MemberType != memberDto.MemberType;

                if (memberTypeChanged)
                {
                    // Delete the old member completely
                    await _memberRepository.Remove(member);

                    // Create new member
                    var newMember = new Member
                    {
                        Id = id, // Keep the same ID
                        FullName = memberDto.FullName,
                        Email = memberDto.Email,
                        MemberType = memberDto.MemberType,
                        ResearchInterests = memberDto.ResearchInterests,
                        ProfileImageUrl = memberDto.ProfileImageUrl,
                        CreatedAt = member.CreatedAt, // Keep original creation date
                        UpdatedAt = DateTime.Now
                    };

                    // Add type-specific details
                    switch (memberDto.MemberType)
                    {
                        case "Student":
                            if (memberDto.StudentDetails != null)
                            {
                                newMember.Student = new Student
                                {
                                    Id = id,
                                    StudentType = memberDto.StudentDetails.StudentType ?? "Ph.D. Courses",
                                    Education = memberDto.StudentDetails.Education,
                                    CurrentUniversity = memberDto.StudentDetails.CurrentUniversity,
                                    Department = memberDto.StudentDetails.Department
                                };
                            }
                            break;
                        case "Faculty":
                            if (memberDto.FacultyDetails != null)
                            {
                                newMember.Faculty = new Faculty
                                {
                                    Id = id,
                                    Title = memberDto.FacultyDetails.Title,
                                    Department = memberDto.FacultyDetails.Department,
                                    University = memberDto.FacultyDetails.University,
                                    Address = memberDto.FacultyDetails.Address,
                                    Phone = memberDto.FacultyDetails.Phone,
                                    Fax = memberDto.FacultyDetails.Fax,
                                    ScholarProfileUrl = memberDto.FacultyDetails.ScholarProfileUrl
                                };
                            }
                            break;
                        case "Alumni":
                            if (memberDto.AlumnusDetails != null)
                            {
                                newMember.Alumnus = new Alumnus
                                {
                                    Id = id,
                                    GraduationType = memberDto.AlumnusDetails.GraduationType,
                                    GraduationDate = memberDto.AlumnusDetails.GraduationDate,
                                    Education = memberDto.AlumnusDetails.Education,
                                    CurrentAffiliation = memberDto.AlumnusDetails.CurrentAffiliation
                                };
                            }
                            break;
                    }

                    // Insert the new member
                    await _memberRepository.Insert(newMember);
                }
                else
                {
                    // If type hasn't changed, just update the existing member
                    member.FullName = memberDto.FullName;
                    member.Email = memberDto.Email;
                    member.ResearchInterests = memberDto.ResearchInterests;
                    member.ProfileImageUrl = memberDto.ProfileImageUrl;
                    member.UpdatedAt = DateTime.Now;

                    // Update type-specific details
                    switch (memberDto.MemberType)
                    {
                        case "Student":
                            if (memberDto.StudentDetails != null && member.Student != null)
                            {
                                member.Student.StudentType = memberDto.StudentDetails.StudentType ?? "Ph.D. Courses";
                                member.Student.Education = memberDto.StudentDetails.Education;
                                member.Student.CurrentUniversity = memberDto.StudentDetails.CurrentUniversity;
                                member.Student.Department = memberDto.StudentDetails.Department;
                            }
                            break;
                        case "Faculty":
                            if (memberDto.FacultyDetails != null && member.Faculty != null)
                            {
                                member.Faculty.Title = memberDto.FacultyDetails.Title;
                                member.Faculty.Department = memberDto.FacultyDetails.Department;
                                member.Faculty.University = memberDto.FacultyDetails.University;
                                member.Faculty.Address = memberDto.FacultyDetails.Address;
                                member.Faculty.Phone = memberDto.FacultyDetails.Phone;
                                member.Faculty.Fax = memberDto.FacultyDetails.Fax;
                                member.Faculty.ScholarProfileUrl = memberDto.FacultyDetails.ScholarProfileUrl;
                            }
                            break;
                        case "Alumni":
                            if (memberDto.AlumnusDetails != null && member.Alumnus != null)
                            {
                                member.Alumnus.GraduationType = memberDto.AlumnusDetails.GraduationType;
                                member.Alumnus.GraduationDate = memberDto.AlumnusDetails.GraduationDate;
                                member.Alumnus.Education = memberDto.AlumnusDetails.Education;
                                member.Alumnus.CurrentAffiliation = memberDto.AlumnusDetails.CurrentAffiliation;
                            }
                            break;
                    }

                    await _memberRepository.Update(member);
                }

                return new ResultModel
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Member updated successfully"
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

        private MemberDto MapMemberToDto(Member member)
        {
            var memberDto = new MemberDto
            {
                Id = member.Id,
                Slug = member.Slug,
                FullName = member.FullName,
                Email = member.Email,
                ResearchInterests = member.ResearchInterests,
                ProfileImageUrl = member.ProfileImageUrl,
                MemberType = member.MemberType,
                CreatedAt = member.CreatedAt,
                UpdatedAt = member.UpdatedAt
            };

            // Add type-specific details
            switch (member.MemberType)
            {
                case "Student":
                    if (member.Student != null)
                    {
                        memberDto.StudentDetails = new StudentDto
                        {
                            StudentType = member.Student.StudentType,
                            Education = member.Student.Education,
                            CurrentUniversity = member.Student.CurrentUniversity,
                            Department = member.Student.Department
                        };
                    }
                    break;
                case "Faculty":
                    if (member.Faculty != null)
                    {
                        memberDto.FacultyDetails = new FacultyDto
                        {
                            Title = member.Faculty.Title,
                            Department = member.Faculty.Department,
                            University = member.Faculty.University,
                            Address = member.Faculty.Address,
                            Phone = member.Faculty.Phone,
                            Fax = member.Faculty.Fax,
                            ScholarProfileUrl = member.Faculty.ScholarProfileUrl
                        };
                    }
                    break;
                case "Alumni":
                    if (member.Alumnus != null)
                    {
                        memberDto.AlumnusDetails = new AlumnusDto
                        {
                            GraduationType = member.Alumnus.GraduationType,
                            GraduationDate = member.Alumnus.GraduationDate,
                            Education = member.Alumnus.Education,
                            CurrentAffiliation = member.Alumnus.CurrentAffiliation
                        };
                    }
                    break;
            }

            return memberDto;
        }

        private async Task<string> GenerateUniqueSlugAsync(string title)
        {
            var baseSlug = SlugHelper.Generate(title);
            var slug = baseSlug;
            var suffix = 2;

            while (await _memberRepository.GetBySlug(slug) != null)
            {
                slug = $"{baseSlug}-{suffix++}";
            }

            return slug;
        }
    }
}