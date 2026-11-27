using System;
using System.Data.Entity;
using System.Linq;

namespace MSE.Services.Documents.Southend.CEDPortal.Repository.Generic
{
    /// <summary>
    /// Generic Repository: offers standard data functions and methods
    /// </summary>
    /// <typeparam name="C"></typeparam>
    /// <typeparam name="T"></typeparam>
    public abstract class GenericRepository<C, T> : IDisposable,
     IGenericRepository<T> where T : class where C : DbContext, new()
    {
        private DbContext _entities;

        protected GenericRepository()
        {
            _entities = new C();
            _entities.Configuration.AutoDetectChangesEnabled = false;
        }

        protected GenericRepository(DbContext context)
        {
            _entities = context;
            _entities.Configuration.AutoDetectChangesEnabled = false;
        }

        public DbContext Context
        {

            get
            {

                return _entities;
   
            }
            set { _entities = value; }
        }

        public virtual IQueryable<T> GetAll()
        {

            IQueryable<T> query = _entities.Set<T>().AsNoTracking();
            return query;
        }

        public IQueryable<T> FindBy(System.Linq.Expressions.Expression<Func<T, bool>> predicate)
        {

            IQueryable<T> query = _entities.Set<T>().AsNoTracking().Where(predicate);
            return query;
        }

        public virtual T Add(T entity)
        {
            return _entities.Set<T>().Add(entity);
        }

        public virtual void Delete(T entity)
        {
            _entities.Set<T>().Remove(entity);
        }

        public virtual void Save()
        {
            _entities.Configuration.AutoDetectChangesEnabled = true;
            _entities.SaveChanges();
        }

        public void Dispose()
        {
            _entities.Dispose();
        }
    }
}
