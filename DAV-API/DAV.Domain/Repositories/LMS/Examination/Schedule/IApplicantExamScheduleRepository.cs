using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Domain.Repositories.LMS.Examination.Schedule
{
    public interface IApplicantExamScheduleRepository : IGenericRepository<ApplicantExamSchedule>
    {
        Task<IReadOnlyList<ApplicantExamSchedule>> GetSchedulesByApplicantIdAndLicenseTypeId(int applicantId, int licenseTypeId);
        Task<List<ApplicantExamSchedule>> GetBySchedulesId(List<int> ids);
        IQueryable<ApplicantExamSchedule> GetAll();
        Task<Page<ApplicantExamSchedule>> GetPageable(Pageable pageable);

        // New method to fetch all records
        Task<List<ApplicantExamScheduleGenderDto>> GetSchedulesWithGender();
        Task<List<ApplicantExamSchedule>> GetByExamScheduleIdAsync(int examScheduleId);
    }
}
