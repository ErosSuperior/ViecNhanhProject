using System.Collections.Generic;
using System.Threading.Tasks;
using ViecNhanh.Domain.Entities;

namespace ViecNhanh.Application.Interfaces.Repositories
{
    public interface ISlidebarRepository
    {
        Task<IEnumerable<Slidebar>> GetActiveSlidebarsAsync();
        Task<Slidebar?> GetByIdAsync(long id);
        Task AddAsync(Slidebar slidebar);
        Task UpdateAsync(Slidebar slidebar);
        Task DeleteAsync(long id);
    }
}