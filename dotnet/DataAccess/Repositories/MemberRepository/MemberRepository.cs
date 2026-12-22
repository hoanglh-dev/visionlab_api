
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.MemberRepository
{
    public class MemberRepository : Repository<Member>, IMemberRepository
    {
        private readonly VisionlabContext _context;

        public MemberRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<(List<Member> Items, int Total)> GetAllMembers(string? memberType, string? keyword, int skip, int take)
        {
            var query = _context.Members.AsQueryable();

            if (!string.IsNullOrEmpty(memberType))
            {
                query = query.Where(m => m.MemberType == memberType);

                if (memberType == "Student")
                {
                    query = query.Include(m => m.Student)
                        .OrderBy(m => m.Student!.StudentType)
                        .ThenBy(m => m.FullName);
                }
                else if (memberType == "Faculty")
                {
                    query = query.Include(m => m.Faculty)
                        .OrderBy(m => m.Faculty!.Title)
                        .ThenBy(m => m.FullName);
                }
                else if (memberType == "Alumni")
                {
                    query = query.Include(m => m.Alumnus)
                        .OrderByDescending(m => m.Alumnus!.GraduationDate)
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
                    (m.Email != null && m.Email.Contains(keyword)) ||
                    (m.ResearchInterests != null && m.ResearchInterests.Contains(keyword)));
            }

            var total = await query.CountAsync();
            var items = await query.AsNoTracking().Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }

        public async Task<Member?> GetMemberByEmail(string email)
        {
            return await _context.Members
                .Include(m => m.Student)
                .Include(m => m.Faculty)
                .Include(m => m.Alumnus)
                .FirstOrDefaultAsync(m => m.Email == email);
        }

        public async Task<(List<Member> Items, int Total)> GetMembersByType(string memberType, int skip, int take)
        {
            var query = _context.Members
                .Where(m => m.MemberType == memberType);

            if (memberType == "Student")
            {
                query = query.Include(m => m.Student)
                    .OrderBy(m => m.Student!.StudentType)
                    .ThenBy(m => m.FullName);
            }
            else if (memberType == "Faculty")
            {
                query = query.Include(m => m.Faculty)
                    .OrderBy(m => m.Faculty!.Title)
                    .ThenBy(m => m.FullName);
            }
            else if (memberType == "Alumni")
            {
                query = query.Include(m => m.Alumnus)
                    .OrderByDescending(m => m.Alumnus!.GraduationDate)
                    .ThenBy(m => m.FullName);
            }

            var total = await query.CountAsync();
            var items = await query.AsNoTracking().Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }

        public async new Task<Member?> Get(Guid id)
        {
            return await _context.Members
                .Include(m => m.Student)
                .Include(m => m.Faculty)
                .Include(m => m.Alumnus)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Member?> GetMemberById(Guid id)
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




        public override async Task<bool> Update(Member member)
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
            return true;
        }

        public async Task<Member?> GetBySlug(string slug)
        {
            return await _context.Members.FirstOrDefaultAsync(x => x.Slug == slug);
        }

        public async Task ChangeMemberType(Member member, Student? student, Faculty? faculty, Alumnus? alumnus)
        {
            var strategy = _context.Database.CreateExecutionStrategy();
            await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _context.Database.BeginTransactionAsync();

                var existingStudent = await _context.Students.FindAsync(member.Id);
                if (existingStudent != null) _context.Students.Remove(existingStudent);
                var existingFaculty = await _context.Faculties.FindAsync(member.Id);
                if (existingFaculty != null) _context.Faculties.Remove(existingFaculty);
                var existingAlumnus = await _context.Alumni.FindAsync(member.Id);
                if (existingAlumnus != null) _context.Alumni.Remove(existingAlumnus);

                _context.Entry(member).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                if (student != null) await _context.Students.AddAsync(student);
                if (faculty != null) await _context.Faculties.AddAsync(faculty);
                if (alumnus != null) await _context.Alumni.AddAsync(alumnus);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            });
        }
    }
}