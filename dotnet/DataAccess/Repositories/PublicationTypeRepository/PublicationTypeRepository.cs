using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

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

        public async Task<List<PublicationType>> GetAllPublicationTypes()
        {
            return await _context.PublicationTypes.OrderBy(pt => pt.TypeName).ToListAsync();
        }

        public async Task<PublicationType> GetPublicationTypeByName(string typeName)
        {
            return await _context.PublicationTypes.FirstOrDefaultAsync(pt => pt.TypeName.ToLower() == typeName.ToLower());
        }
    }
} 