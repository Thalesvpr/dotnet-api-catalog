using Domain.BaseAbstractions;
using Infrastructure.Data;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.BaseAbstractions;

public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
{
    private readonly ApplicationDbContext _context;
    
    public BaseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<T> AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
        return entity;
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
        return entity != null && !entity.IsDeleted ? entity : null;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await Task.FromResult(
            _context.Set<T>()
                .AsEnumerable()
                .Where(e => !e.IsDeleted)
                .ToList()
        );
    }

    public async Task<T> UpdateAsync(T entity)
    {
        entity.Touch();
        _context.Set<T>().Update(entity);
        return entity;
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await _context.Set<T>().FindAsync(id);
            
        if (entity == null || entity.IsDeleted)
        {
            throw new InvalidOperationException($"Entity with ID {id} not found.");
        }
        
        entity.MarkAsDeleted();
    }
}