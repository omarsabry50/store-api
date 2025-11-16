using Microsoft.EntityFrameworkCore;
using Store.Omar.Domain.Cotracts;
using Store.Omar.Domain.Entities;
using Store.Omar.Domain.Entities.Products;
using Store.Omar.Presistance.Data.Contexts;

namespace Store.Omar.Presistance.Repositories
{
    public class GenaricRepository<TKey, TEntity>(StoreDbContext _context) : IGenaricRepository<TKey, TEntity> where TEntity : BaseEntity<TKey>
    {
        public async Task<IEnumerable<TEntity>> GetAllAsync(bool changeTracker = false)
        {
            if (typeof(TEntity) == typeof(Product))
            {
                return changeTracker ? await _context.Products.Include(p => p.Brand).Include(p => p.Type).ToListAsync() as IEnumerable<TEntity>
                : await _context.Products.Include(p => p.Brand).Include(p => p.Type).AsNoTracking().ToListAsync() as IEnumerable<TEntity>;
            }
            return changeTracker ? await _context.Set<TEntity>().ToListAsync()
                 : await _context.Set<TEntity>().AsNoTracking().ToListAsync();
        }

        public async Task<TEntity?> GetAsync(TKey key)
        {
            if (typeof(TEntity) == typeof(Product))
            {
                return await _context.Products.Include(p => p.Brand).Include(p => p.Type).FirstOrDefaultAsync(p=>p.Id == key as int?) as TEntity;

            }
            return await _context.Set<TEntity>().FindAsync();
        }



        public async Task AddAsync(TEntity entity)
        {
            await _context.AddAsync(entity);
        }
        public void Update(TEntity entity)
        {
            _context.Update(entity);
        }
        public void DeleteAsync(TEntity entity)
        {
            _context.Remove(entity);
        }




    }
}
