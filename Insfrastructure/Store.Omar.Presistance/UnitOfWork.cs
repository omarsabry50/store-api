using Store.Omar.Domain.Cotracts;
using Store.Omar.Domain.Entities;
using Store.Omar.Presistance.Data.Contexts;
using Store.Omar.Presistance.Repositories;
using System.Collections.Concurrent;

namespace Store.Omar.Presentation
{
    public class UnitOfWork(StoreDbContext _context) : IUnitOfWork
    {
        //private Dictionary<string, object> _repositories = new Dictionary<string, object>();
        //public IGenaricRepository<TKey, TEntity> GetRepository<TKey, TEntity>() where TEntity : BaseEntity<TKey>
        //{
        //    var type = typeof(TEntity).Name;
        //    if (!_repositories.ContainsKey(type))
        //    {
        //        var repository = new GenaricRepository<TKey, TEntity>(_context);
        //        _repositories.Add(type,repository);
        //    }

        //    return (IGenaricRepository<TKey, TEntity>)_repositories[type];
        //}
        private ConcurrentDictionary<string, object> _repositories = new ConcurrentDictionary<string, object>();

        public IGenaricRepository<TKey, TEntity> GetRepository<TKey, TEntity>() where TEntity : BaseEntity<TKey>
        {
            return (IGenaricRepository<TKey, TEntity>)_repositories.GetOrAdd(typeof(TEntity).Name, new GenaricRepository<TKey, TEntity>(_context));
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
