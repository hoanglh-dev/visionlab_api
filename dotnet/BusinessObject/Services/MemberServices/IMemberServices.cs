using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using BusinessObject.DTOs.Member;
using BusinessObject.Models;

namespace BusinessObject.Services.MemberServices
{
    public interface IMemberServices
    {
        Task<ResultModel> GetAllMembers(string memberType = null, string keyword = null);
        Task<ResultModel> GetMemberById(string idOrSlug);
        Task<ResultModel> GetMembersByType(string memberType);
        Task<ResultModel> CreateMember(MemberCreateDto memberDto);
        Task<ResultModel> UpdateMember(Guid id, MemberUpdateDto memberDto);
        Task<ResultModel> DeleteMember(Guid id);
    }
} 