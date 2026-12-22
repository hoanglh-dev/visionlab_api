
using BusinessObject.DTOs.Member;
using BusinessObject.Models;

namespace BusinessObject.Services.MemberServices
{
    public interface IMemberServices
    {
        Task<ResultModel> GetAllMembers(string? memberType = null, string? keyword = null, int page = 1, int pageSize = 20);
        Task<ResultModel> GetMemberById(string idOrSlug);
        Task<ResultModel> GetMembersByType(string memberType, int page = 1, int pageSize = 20);
        Task<ResultModel> CreateMember(MemberCreateDto memberDto);
        Task<ResultModel> UpdateMember(Guid id, MemberUpdateDto memberDto);
        Task<ResultModel> DeleteMember(Guid id);
    }
} 