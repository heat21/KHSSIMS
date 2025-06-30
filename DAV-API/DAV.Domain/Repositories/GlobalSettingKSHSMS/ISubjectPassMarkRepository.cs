using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories
{
    public interface ISubjectPassMarkRepository : IGenericRepository<SubjectPassMark>
    {
        Task<Page<SubjectPassMark>> GetPageable(Pageable pageable);
        IQueryable<SubjectPassMark> Queryable();
    }
}
