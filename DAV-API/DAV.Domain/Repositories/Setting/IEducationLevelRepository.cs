using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DAV.Domain.Repositories.Settings
{
    public interface IEducationLevelRepository: IGenericRepository<EducationLevel>
    {
        Task<Page<EducationLevel>> GetPageable(Pageable pageable);
        Task<bool> AnyAsync(Expression<Func<EducationLevel, bool>> predicate);
        Task<EducationLevel?> FindAsync(Expression<Func<EducationLevel, bool>> predicate);



    }
}
