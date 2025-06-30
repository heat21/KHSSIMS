using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;

namespace DAV.Domain.Repositories.LMS.Examination
{
    public interface IExamDetailRepository : IGenericRepository<ExamDetail>
    {
        Task GetExamDetailsByExamIdAsync(object id);
        Task<Page<ExamDetail>> GetPageable(Pageable pageable);
    }
}
