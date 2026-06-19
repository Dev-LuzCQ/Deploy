

using System.Collections;
using Lab10_LuzCama.Domain.Ports.IRepositories;
using Lab10_LuzCama.Infrastructure;
using Lab10_LuzCama.Infrastructure.Adapters.Repositories;

public class UnitOfWork : IUnitOfWork
{ 
    private Hashtable? _repositories;
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        _repositories = new Hashtable();
    }

    public IRepository<TEntity> GetRepository<TEntity>() where TEntity : class
    {
        string type = typeof(TEntity).Name;

        if (_repositories.ContainsKey(type))
        {
            return (IRepository<TEntity>)_repositories[type]!;
        }

        var repositoryType = typeof(Repository<>);
        object? repositoryInstance = Activator.CreateInstance(
            repositoryType.MakeGenericType(typeof(TEntity)), 
            _context
        );

        if (repositoryInstance != null)
        {
            _repositories.Add(type, repositoryInstance);
            return (IRepository<TEntity>)repositoryInstance;
        }

        throw new Exception($"Could not create repository instance for type {type}");
    }
    public int SaveChanges()
    {
        return _context.SaveChanges();
    }
    
    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}   