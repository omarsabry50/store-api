using Store.Omar.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Omar.Domain.Cotracts
{
    public interface IUnitOfWork
    {
        IGenaricRepository<TKey,TEntity> GetRepository<TKey, TEntity>() where TEntity : BaseEntity<TKey>;

        Task<int> SaveChangesAsync();
    }
}
