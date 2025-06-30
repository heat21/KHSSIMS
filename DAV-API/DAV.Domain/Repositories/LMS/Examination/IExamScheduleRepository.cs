using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;

namespace DAV.Domain.Repositories.LMS.Examination
{
    public interface IExamScheduleRepository : IGenericRepository<ExamSchedule>
    {
        Task<Page<ExamSchedule>> GetPageable(Pageable pageable);
		Task<IEnumerable<ExamSchedule>> GetByExamTypeAsync(ExamType examType);
        Task<List<ExamSchedule>> GetFilteredAsync(ExamScheduleSearchDto searchDto);
       
    }
}
