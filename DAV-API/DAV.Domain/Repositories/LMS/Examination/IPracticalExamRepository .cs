using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;

namespace DAV.Domain.Repositories.LMS.Examination
{
    public interface IPracticalExamRepository : IGenericRepository<PracticalExam>
    {
        Task CreateExamAsync(object latestExam);
     Task<Page<PracticalExam>> GetPageable(Pageable pageable);
        Task<List<PracticalExam>> GetFilteredAsync(PracticaSearchDto searchDto);
        Task<IReadOnlyList<PracticalExam>> GetMostRecent();
        Task<List<PracticalExam>> GetExamsByApplicantIdAsync(int applicantId);
    }
}
