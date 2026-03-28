using Cms.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repos
{
    public class BaseRepository<T>where T : class
    {
        protected readonly AppDBContext _context;
        private readonly DbSet<T>_dbSet;
        public BaseRepository(AppDBContext context)
        {
            _context = context;
            _dbSet =_context.Set<T>();     
        }
        public IEnumerable<T> GetAll()
        {
            return _dbSet.AsNoTracking().ToList();
        }
        public T Get(int id)
        {
            return _dbSet.Find(id);
        }
        public bool Delete(int id)
        {
            var entity=_dbSet.Find(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                _context.SaveChanges();
                return true;
            }
            else return false;
        }
        public void Insert(T entity)
        {
            _dbSet.Add(entity);
            _context.SaveChanges();
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
            _context.SaveChanges();
        }
        public void RemoveRange(IEnumerable<T>entities)
        {
            _dbSet.RemoveRange(entities);
            _context.SaveChanges();
        }

    }
}
