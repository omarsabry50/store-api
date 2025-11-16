using Store.Omar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Omar.Domain.Cotracts
{
    public interface IGenaricRepository<TKey,TEntity> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(bool changeTracker = false);
        Task<TEntity?> GetAsync(TKey key);

        Task AddAsync(TEntity entity);

        void Update(TEntity entity);

        void DeleteAsync(TEntity entity);

    }
}
