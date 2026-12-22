
using DataAccess.Models;
using DataAccess.Repositories.GenericRepository;

using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories.PublicationTypeRepository
{
    public class PublicationTypeRepository : Repository<PublicationType>, IPublicationTypeRepository
    {
        private readonly VisionlabContext _context;
        
        public PublicationTypeRepository(VisionlabContext context) : base(context)
        {
            _context = context;
        }

        public async Task<(List<PublicationType> Items, int Total)> GetPaged(int skip, int take)
        {
            var query = _context.PublicationTypes.AsNoTracking();
            var total = await query.CountAsync();
            var items = await query.OrderBy(pt => pt.TypeName).Skip(skip).Take(take).ToListAsync();
            return (items, total);
        }

        public async Task<List<PublicationType>> GetAllPublicationTypes()
        {
            return await _context.PublicationTypes.OrderBy(pt => pt.TypeName).ToListAsync();
        }

        public async Task<PublicationType?> GetPublicationTypeByName(string? typeName)
        {
            if (string.IsNullOrEmpty(typeName)) return null;
            return await _context.PublicationTypes.FirstOrDefaultAsync(pt => pt.TypeName.ToLower() == typeName.ToLower());
        }
    }
} 