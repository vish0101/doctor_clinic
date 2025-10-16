using System.Linq.Expressions;

namespace backend_api.Repositories
{
    public interface ICommonRepository<T> where T : class
    {
        IQueryable<T> GetAll();
        //IQueryable<T> Find(Expression<Func<T, bool>> predicate);

        Task<List<T>> GetAllAsync();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> GetByIdAsync(Guid id);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

        Task<T> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
