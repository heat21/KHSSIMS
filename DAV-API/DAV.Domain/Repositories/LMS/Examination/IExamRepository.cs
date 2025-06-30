using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Domain.Models.LMS.Examination;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System.Linq.Expressions;

namespace DAV.Domain.Repositories.LMS.Examination
{
    public interface IExamRepository : IGenericRepository<Exam>
    {
        Task CreateExamAsync(object latestExam);
        Task<Exam> GetLatestExamByApplicantIdAsync(int applicantId);
        Task<Page<Exam>> GetPageable(Pageable pageable);
		Task<List<Exam>> GetFilteredAsync(ExamResultSearchDto searchDto);
        Task<IReadOnlyList<Exam>> GetGeneratingByLicenseTypeId(int applicant, int licenseTypeId);
        Task<List<Exam>> GetExamHistoryByApplicantIdAsync(int applicantId);
        Task<List<Exam>> GetPendingRequestsAsync();
        Task<Exam> ApproveExamAsync(int examId);
        Task<IReadOnlyList<Exam>> GetApprovedExamsAsync(DateTime cutoffDate);
        Task<List<Exam>> GetExamsByApplicantIdAsync(int applicantId);

    }
}
