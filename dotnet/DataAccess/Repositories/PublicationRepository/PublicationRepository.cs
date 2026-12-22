
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.PublicationRepository
{
    public class PublicationRepository : Repository<Publication>, IPublicationRepository
    {
        private readonly VisionlabContext _context;

        public PublicationRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Publication>> GetRecentPublications(int limit)
        {
            return await _context.Publications
                .AsNoTracking()
                .Include(p => p.PublicationType)
                .Include(p => p.Keywords)
                .OrderByDescending(p => p.PublishedDate)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<(List<Publication> Items, int Total)> GetAllPublications(string? publicationTypeName, string? keyword, int? year, int skip, int take)
        {
            var query = _context.Publications
                .Include(p => p.PublicationType)
                .Include(p => p.Keywords)
                .Include(p => p.PublicationAuthorRelations)
                    .ThenInclude(par => par.Member)
                .AsQueryable();

            if (!string.IsNullOrEmpty(publicationTypeName))
            {
                query = query.Where(p => p.PublicationType.TypeName.Contains(publicationTypeName));
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p =>
                    p.Title.Contains(keyword) ||
                    (p.Abstract != null && p.Abstract.Contains(keyword)) ||
                    p.Authors.Contains(keyword) ||
                    p.Keywords.Any(k => k.KeywordName.Contains(keyword)));
            }

            if (year.HasValue)
            {
                var start = new DateOnly(year.Value, 1, 1);
                var end = start.AddYears(1);
                query = query.Where(p => p.PublishedDate >= start && p.PublishedDate < end);
            }

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(p => p.PublishedDate).AsNoTracking().Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }

        public async Task<List<Publication>> GetPublicationsByAuthor(Guid memberId)
        {
            return await _context.Publications
                .Include(p => p.PublicationType)
                .Include(p => p.Keywords)
                .Include(p => p.PublicationAuthorRelations)
                .Where(p => p.PublicationAuthorRelations.Any(par => par.MemberId == memberId))
                .OrderByDescending(p => p.PublishedDate)
                .AsNoTracking().ToListAsync();
        }

        public async Task<List<Publication>> GetPublicationsByKeyword(string keyword)
        {
            return await _context.Publications
                .Include(p => p.PublicationType)
                .Include(p => p.Keywords)
                .Include(p => p.PublicationAuthorRelations)
                    .ThenInclude(par => par.Member)
                .Where(p => p.Keywords.Any(k => k.KeywordName.Contains(keyword)))
                .OrderByDescending(p => p.PublishedDate)
                .AsNoTracking().ToListAsync();
        }

        public async Task<(List<Publication> Items, int Total)> GetPublicationsByType(Guid typeId, int skip, int take)
        {
            var query = _context.Publications
                .Include(p => p.PublicationType)
                .Include(p => p.Keywords)
                .Include(p => p.PublicationAuthorRelations)
                    .ThenInclude(par => par.Member)
                .Where(p => p.PublicationTypeId == typeId)
                .OrderByDescending(p => p.PublishedDate)
                .AsNoTracking();

            var total = await query.CountAsync();
            var items = await query.Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }

        public async Task<List<PublicationAuthorRelation>> GetAuthorRelationsByPublicationId(Guid publicationId)
        {
            return await _context.PublicationAuthorRelations
                .Where(par => par.PublicationId == publicationId)
                .AsNoTracking().ToListAsync();
        }

        public async Task<PublicationKeyword?> GetKeywordByName(string keywordName)
        {
            return await _context.PublicationKeywords
                .FirstOrDefaultAsync(k => k.KeywordName.ToLower() == keywordName.ToLower());
        }

        public async Task<List<string>> GetAllKeywords(Guid publicationId)
        {
            var publication = await _context.Publications
                .Include(p => p.Keywords)
                .FirstOrDefaultAsync(p => p.Id == publicationId);

            if (publication == null)
                return new List<string>();

            return publication.Keywords
                .Select(k => k.KeywordName.ToLower())
                .ToList();
        }

        public async Task AddAuthorRelation(PublicationAuthorRelation relation)
        {
            _context.PublicationAuthorRelations.Add(relation);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAuthorRelation(PublicationAuthorRelation relation)
        {
            _context.PublicationAuthorRelations.Remove(relation);
            await _context.SaveChangesAsync();
        }

        public async Task<Publication?> GetPublicationById(Guid id)
        {
            return await _context.Publications
                .Include(p => p.PublicationType)
                .Include(p => p.Keywords)
                .Include(p => p.PublicationAuthorRelations)
                    .ThenInclude(par => par.Member)
                        .ThenInclude(m => m.Faculty)
                .Include(p => p.PublicationAuthorRelations)
                    .ThenInclude(par => par.Member)
                        .ThenInclude(m => m.Student)
                .Include(p => p.PublicationAuthorRelations)
                    .ThenInclude(par => par.Member)
                        .ThenInclude(m => m.Alumnus)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Publication?> GetBySlug(string slug)
        {
            return await _context.Publications.FirstOrDefaultAsync(x => x.Slug == slug);
        }
    }
}