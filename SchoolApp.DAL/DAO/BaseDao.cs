

using Microsoft.EntityFrameworkCore;

namespace SchoolApp.DAL.DAO
{
    public abstract class BaseDao<TEntity> where TEntity : class    
    {
        private readonly DbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public BaseDao(DbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public virtual IEnumerable<TEntity> GetAll()
        {
            return _dbSet.AsNoTracking().ToList();
        }

        public virtual TEntity GetById(int id)
        {
            return _dbSet.Find(id) ?? throw new NullReferenceException();
        }

        public virtual void Add(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public virtual void Update(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            _dbSet.Update(entity);
            _context.SaveChanges();
        }

        public virtual void Remove(int id)
        {
            var entity = GetById(id);
            _dbSet.Remove(entity);
            _context.SaveChanges();
        }
    }
}
