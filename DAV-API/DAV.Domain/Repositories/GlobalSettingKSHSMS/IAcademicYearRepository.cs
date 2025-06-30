using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Repositories;

public interface IAcademicYearRepository : IGenericRepository<FiscalYear>
{
    Task<Page<FiscalYear>> GetPageable(Pageable pageable);
    IQueryable<FiscalYear> Queryable();
    //Task<FiscalYear> GetByIdAsync(int id); // Add this method
}