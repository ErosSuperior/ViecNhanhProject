using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ViecNhanh.Application.Interfaces.Repositories;
using ViecNhanh.Domain.Entities;

using ViecNhanh.Infrastructure.Persistence;

namespace ViecNhanh.Infrastructure.Repositories
{
    public class SlidebarRepository : ISlidebarRepository
    {
        private readonly AppDbContext _context;
        public SlidebarRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Slidebar>> GetActiveSlidebarsAsync()
        {
            return await _context.Slidebars
                .Where(s => s.IsActive && (s.StartTime == null || s.StartTime <= System.DateTime.Now) && (s.EndTime == null || s.EndTime >= System.DateTime.Now))
                .OrderBy(s => s.DisplayOrder)
                .ToListAsync();
        }

        public async Task<Slidebar?> GetByIdAsync(long id)
        {
            return await _context.Slidebars.FindAsync(id);
        }

        public async Task AddAsync(Slidebar slidebar)
        {
            await _context.Slidebars.AddAsync(slidebar);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Slidebar slidebar)
        {
            _context.Slidebars.Update(slidebar);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var entity = await _context.Slidebars.FindAsync(id);
            if (entity != null)
            {
                _context.Slidebars.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}