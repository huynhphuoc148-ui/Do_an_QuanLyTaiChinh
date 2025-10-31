using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace DAL.Repository
{
    public class BusRepository<T> where T : class
    {
        private readonly QLTaiChinhContext _context;
        private readonly DbSet<T> _dbSet;

        public BusRepository(QLTaiChinhContext context)
        {
            _context = context;
            _dbSet = context.Set<T>(); // 👈 rất quan trọng
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity); // 👈 Add vào DbSet<T>
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
            _context.SaveChanges();
        }

        public IEnumerable<T> GetAll()
        {
            return _dbSet.ToList();
        }
    }
}
