using Microsoft.EntityFrameworkCore;
using OptimaSyncApp.Core.Exceptions;
using OptimaSyncApp.Core.Models;
using OptimaSyncApp.Core.Services;
using OptimaSyncApp.Entityframework.DbContextFactory;

namespace OptimaSyncApp.Entityframework.Services;

public class ReferenceDataService<T>(AppDbContext dbContext) : IReferenceDataService<T>
    where T : class, IReferenceDataEntity<T>
{
    private readonly AppDbContext _dbContext = dbContext;

    public async Task<T> CreateAsync(T entity, CancellationToken ct = default)
    {
        var created = await _dbContext.Set<T>().AddAsync(entity, ct);
        await _dbContext.SaveChangesAsync(ct);
        return created.Entity;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await _dbContext.Set<T>().FirstOrDefaultAsync(x => x.Id == id, ct);

        if (entity is null)
            return false;

        _dbContext.Set<T>().Remove(entity);
        await _dbContext.SaveChangesAsync(ct);
        return true;
    }

    public async Task<IEnumerable<T>> GetAsync(CancellationToken ct = default)
    {
        return await _dbContext.Set<T>()
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<T> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _dbContext.Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException($"{typeof(T).Name} was not found");
    }

    public async Task<T> UpdateAsync(T entity, CancellationToken ct = default)
    {
        var existing = await _dbContext.Set<T>()
            .FirstOrDefaultAsync(x => x.Id == entity.Id, ct)
            ?? throw new NotFoundException($"{typeof(T).Name} was not found");

        existing.MergeWith(entity);
        await _dbContext.SaveChangesAsync(ct);
        return existing;
    }
}
