
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.NewsRepository
{
    public class NewsRepository : Repository<News>, INewsRepository
    {
        private readonly VisionlabContext _context;
        public NewsRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<(List<News> Items, int Total)> GetAllNews(string? category, string? keyword, int skip, int take)
        {
            var query = _context.News.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(n => n.Category == category);
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(n =>
                    n.Title.Contains(keyword) ||
                    n.Content.Contains(keyword) ||
                    (n.ShortDescription != null && n.ShortDescription.Contains(keyword)));
            }

            var total = await query.CountAsync();
            var items = await query.OrderByDescending(n => n.CreatedAt).AsNoTracking().Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }

        public async Task<List<News>> GetLatestNews(int count)
        {
            return await _context.News
                .OrderByDescending(n => n.PublishedDate)
                .Take(count)
                .AsNoTracking().ToListAsync();
        }

        public async Task<List<News>> GetNewsByAuthor(Guid authorId)
        {
            return await _context.News
                .Where(n => n.AuthorId == authorId)
                .OrderByDescending(n => n.CreatedAt)
                .AsNoTracking().ToListAsync();
        }

        public async Task<List<News>> GetNewsByCategory(string category)
        {
            if (string.IsNullOrEmpty(category))
            {
                return await _context.News
                    .OrderByDescending(n => n.CreatedAt)
                    .AsNoTracking().ToListAsync();
            }

            return await _context.News
                .Where(n => n.Category == category)
                .OrderByDescending(n => n.CreatedAt)
                .AsNoTracking().ToListAsync();
        }




        public async Task<News?> GetNewsWithDetails(Guid id)
        {
            return await _context.News
                .Include(n => n.Author)
                .Include(n => n.Comments)
                .ThenInclude(c => c.Replies)
                .Include(n => n.Comments)
                .ThenInclude(c => c.CommentReactions)
                .Include(n => n.Reactions)
                .Include(n => n.Publications)
                .ThenInclude(p => p.PublicationType)
                .Include(n => n.Categories)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task AdjustCommentsCount(Guid newsId, int delta)
        {
            await _context.News
                .Where(n => n.Id == newsId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(
                    n => n.CommentsCount,
                    n => ((n.CommentsCount ?? 0) + delta) < 0 ? 0 : (n.CommentsCount ?? 0) + delta));
        }

        public async Task<News?> GetBySlug(string slug)
        {
            return await _context.News.FirstOrDefaultAsync(x => x.Slug == slug);
        }
    }
}