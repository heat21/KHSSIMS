using DAV.Domain.Specifications;

namespace DAV.Domain.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetEntityWithSpec(ISpecification<T> spec);
        Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec);
        Task<IReadOnlyList<T>> ListsAsync(ISpecification<T> spec);

        Task<int> CountAsync(ISpecification<T> spec);
        Task<IReadOnlyList<T>> GetAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> GetByIdAsyncDecimal(decimal id);
        Task<bool> CreateAsync(T entity);
        Task<bool> CreateAsync(IEnumerable<T> entity);
		Task<T> CreateAndGetAsync(T entity);
		Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task DeleteAsync(List<T> entity);
        Task AddAudit(decimal accidentId);
        Task DeleteAllAsync(IEnumerable<T> entities);
    }
}