using InternalTicketingSystem.Repositories;
using InternalTicketingSystem.Data;
using Microsoft.EntityFrameworkCore;
using InternalTicketingSystem.Models;

namespace InternalTicketingSystem.Repositories
{
    public class GenericRepository<T>:IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _appDbContext;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
            _dbSet = _appDbContext.Set<T>();
        }

        public T AddRecord(T entity)
        {
            _dbSet.Add(entity);
            _appDbContext.SaveChanges();
            return entity;
        }

        public List<T> GetRecordByUserID(int id)
        {
            return _dbSet
                .Where(e => EF.Property<int>(e, "UserId") == id)
                .ToList();
        }

        public List<T> GetAllRecords()
        {
            return _dbSet.ToList();
        }

        public T  GetRecordByID(int id)
        {
            return _dbSet.Find(id);
        }

        public T UpdateRecord(T entity)
        {
            var existing = _dbSet.Local.FirstOrDefault(e =>
                _appDbContext.Entry(e).Property("TicketId").CurrentValue.Equals(
                _appDbContext.Entry(entity).Property("TicketId").CurrentValue));

            if (existing != null)
            {
                _appDbContext.Entry(existing).State = EntityState.Detached;
            }

            _dbSet.Update(entity);
            _appDbContext.SaveChanges();
            return entity;
        }


        public int DeleteRecord(int id)
        {
            var record= _dbSet.Find(id);
            _dbSet.Remove(record);
            _appDbContext.SaveChanges();
            return id;
        }

    }
}
