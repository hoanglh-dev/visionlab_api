using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repository.MemberRepository
{
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        private readonly VisionlabContext _context;

        public MemberRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Member>> GetAllMembers(string memberType = null, string keyword = null)
        {
            var query = _context.Members.AsQueryable();

            if (!string.IsNullOrEmpty(memberType))
            {
                query = query.Where(m => m.MemberType == memberType);

                if (memberType == "Student")
                {
                    query = query.Include(m => m.Student)
                        .OrderBy(m => m.Student.StudentType)
                        .ThenBy(m => m.FullName);
                }
                else if (memberType == "Faculty")
                {
                    query = query.Include(m => m.Faculty)
                        .OrderBy(m => m.Faculty.Title)
                        .ThenBy(m => m.FullName);
                }
                else if (memberType == "Alumni")
                {
                    query = query.Include(m => m.Alumnus)
                        .OrderByDescending(m => m.Alumnus.GraduationDate)
                        .ThenBy(m => m.FullName);
                }
            }
            else
            {
                query = query
                    .Include(m => m.Student)
                    .Include(m => m.Faculty)
                    .Include(m => m.Alumnus)
                    .OrderBy(m => m.MemberType)
                    .ThenBy(m => m.FullName);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(m =>
                    m.FullName.Contains(keyword) ||
                    m.Email.Contains(keyword) ||
                    m.ResearchInterests.Contains(keyword));
            }

            return await query.ToListAsync();
        }

        public async Task<Member> GetMemberByEmail(string email)
        {
            return await _context.Members
                .Include(m => m.Student)
                .Include(m => m.Faculty)
                .Include(m => m.Alumnus)
                .FirstOrDefaultAsync(m => m.Email == email);
        }

        public async Task<List<Member>> GetMembersByType(string memberType)
        {
            var query = _context.Members
                .Where(m => m.MemberType == memberType);

            if (memberType == "Student")
            {
                query = query.Include(m => m.Student)
                    .OrderBy(m => m.Student.StudentType)
                    .ThenBy(m => m.FullName);
            }
            else if (memberType == "Faculty")
            {
                query = query.Include(m => m.Faculty)
                    .OrderBy(m => m.Faculty.Title)
                    .ThenBy(m => m.FullName);
            }
            else if (memberType == "Alumni")
            {
                query = query.Include(m => m.Alumnus)
                    .OrderByDescending(m => m.Alumnus.GraduationDate)
                    .ThenBy(m => m.FullName);
            }

            return await query.ToListAsync();
        }

        public async new Task<Member> Get(Guid id)
        {
            return await _context.Members
                .Include(m => m.Student)
                .Include(m => m.Faculty)
                .Include(m => m.Alumnus)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Member> GetMemberById(Guid id)
        {
            return await _context.Members
                .Include(m => m.Student)
                .Include(m => m.Faculty)
                .Include(m => m.Alumnus)
                .Include(m => m.PublicationAuthorRelations)
                    .ThenInclude(par => par.Publication)
                        .ThenInclude(p => p.PublicationType)
                .Include(m => m.PublicationAuthorRelations)
                    .ThenInclude(par => par.Publication)
                        .ThenInclude(p => p.Keywords)
                .Include(m => m.News)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task RemoveStudent(Student student)
        {
            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveFaculty(Faculty faculty)
        {
            _context.Faculties.Remove(faculty);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAlumnus(Alumnus alumnus)
        {
            _context.Alumni.Remove(alumnus);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Member member)
        {
            _context.Entry(member).State = EntityState.Modified;

            // Handle type-specific entities
            if (member.Student != null)
            {
                _context.Entry(member.Student).State = EntityState.Modified;
            }
            if (member.Faculty != null)
            {
                _context.Entry(member.Faculty).State = EntityState.Modified;
            }
            if (member.Alumnus != null)
            {
                _context.Entry(member.Alumnus).State = EntityState.Modified;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<Member?> GetBySlug(string slug)
        {
            return await _context.Members.FirstOrDefaultAsync(x => x.Slug == slug);
        }
    }
}