using System;
using System.Linq;
using System.Linq.Expressions;

namespace MSE.Services.Documents.Southend.CEDPortal.Repository.Generic
{
    public interface IGenericRepository<T>:IDisposable where T : class
    {
        IQueryable<T> GetAll();
        IQueryable<T> FindBy(Expression<Func<T, bool>> predicate);
        T Add(T entity);
        void Delete(T entity);
        void Save();
    }
}
