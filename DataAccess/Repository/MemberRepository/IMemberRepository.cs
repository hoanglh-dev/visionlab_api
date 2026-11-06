using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

namespace DataAccess.Repository.MemberRepository
{
    public interface IMemberRepository : IRepository<Member>
    {
        Task<List<Member>> GetAllMembers(string memberType = null, string keyword = null);
        Task<Member> GetMemberByEmail(string email);
        Task<List<Member>> GetMembersByType(string memberType);
        Task<Member> GetMemberById(Guid id);
        Task<Member?> GetBySlug(string slug);
        Task RemoveStudent(Student student);
        Task RemoveFaculty(Faculty faculty);
        Task RemoveAlumnus(Alumnus alumnus);
    }
}