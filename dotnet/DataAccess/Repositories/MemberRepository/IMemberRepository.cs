
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repositories.MemberRepository
{
    public interface IMemberRepository : IRepository<Member>
    {
        Task<(List<Member> Items, int Total)> GetAllMembers(string? memberType, string? keyword, int skip, int take);
        Task<Member?> GetMemberByEmail(string email);
        Task<(List<Member> Items, int Total)> GetMembersByType(string memberType, int skip, int take);
        Task<Member?> GetMemberById(Guid id);
        Task<Member?> GetBySlug(string slug);
        Task ChangeMemberType(Member member, Student? student, Faculty? faculty, Alumnus? alumnus);
    }
}