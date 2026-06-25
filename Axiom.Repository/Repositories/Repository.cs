using Axiom.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using Axiom.Database.Data;
using System.Globalization;
using Axiom.Database.Auditing;

namespace Axiom.Repository.Repositories;

public class Repository<T> : IRepository<T> where T : class, IAuditableEntity
{
    protected readonly AxiomDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(AxiomDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await DbSet.ToListAsync();
    }

    public async Task<T?> GetByIdAsync(long id)
    {
        return await DbSet.FindAsync(GetPrimaryKeyValue(id));
    }

    public async Task<T> AddAsync(T entity)
    {
        entity.Id = 0;
        
        await DbSet.AddAsync(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        Context.Entry(entity).State = EntityState.Modified;
        await Context.SaveChangesAsync();
    }

    public async Task DeleteAsync(long id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            DbSet.Remove(entity);
            await Context.SaveChangesAsync();
        }
    }

    private object GetPrimaryKeyValue(long id)
    {
        var entityType = Context.Model.FindEntityType(typeof(T))
            ?? throw new InvalidOperationException($"Entity type '{typeof(T).Name}' is not part of the current DbContext model.");

        var key = entityType.FindPrimaryKey()
            ?? throw new InvalidOperationException($"Entity type '{typeof(T).Name}' does not have a primary key.");

        if (key.Properties.Count != 1)
        {
            throw new NotSupportedException($"Entity type '{typeof(T).Name}' has a composite primary key and is not supported by id-based CRUD.");
        }

        var keyType = Nullable.GetUnderlyingType(key.Properties[0].ClrType) ?? key.Properties[0].ClrType;
        return Convert.ChangeType(id, keyType, CultureInfo.InvariantCulture);
    }
}
