

namespace Lab10_LuzCama.Domain.Ports.IRepositories;

public interface IUnitOfWork : IDisposable
{
    IRepository<TEntity> GetRepository<TEntity>() where TEntity : class;
    
    int SaveChanges();
    Task<int> SaveChangesAsync(); 
    
}