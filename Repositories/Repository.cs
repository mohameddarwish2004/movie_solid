using Microsoft.EntityFrameworkCore;
using Movie_Project.DataAccess;
using Movie_Project.Models;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Movie_Project.Repositories
{
    public class Repository<T> where T : class
    {
        private ApplicationDbContext Db = new();
        private DbSet<T> _dbSet;
        public Repository()
        {

            _dbSet = Db.Set<T>();
        }

        public async Task<T> createAsync(T entity, CancellationToken cancellationToken = default)
        {
            var entityCreated = await _dbSet.AddAsync(entity, cancellationToken);

            return entityCreated.Entity;
        }
        public void update(T entity)
        {
            _dbSet.Update(entity);
        }
        public void delete(T entity)
        {
            _dbSet.Remove(entity);
        }
        public async Task<IEnumerable<T>> GetAsync(Expression<Func<T, bool>>? expression = null, bool tracked = true, CancellationToken cancellationToken = default)
        {
            var entities = _dbSet.AsQueryable();
            if (expression != null)

                entities = entities.Where(expression);

            if (!tracked)
                entities = entities.AsNoTracking();


            return await entities.ToListAsync(cancellationToken);
        }
        public async Task<T?> GetOne(Expression<Func<T, bool>>? expression = null, bool tracked = true, CancellationToken cancellationToken = default)
        {

            return (await GetAsync(expression, tracked, cancellationToken)).FirstOrDefault();
        }

        public int commit()
        {
            try
            {
                return Db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while saving changes to the database.", ex);
            }

        }



    }

}
