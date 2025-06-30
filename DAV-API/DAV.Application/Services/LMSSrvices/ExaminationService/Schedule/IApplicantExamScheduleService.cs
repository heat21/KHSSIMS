using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using System.Collections.Generic;
using System.Threading.Tasks;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.LMS.ApplicantRegistration;

namespace DAV.Application.Services.LMSServices.ExaminationService.Schedule
{
    public interface IApplicantExamScheduleService
    {
        Task<ResultMessageDto> Create(ApplicantExamScheduleDto dto);
        Task<ApiItemResponse<ApplicantExamScheduleDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ApplicantExamScheduleDto>> GetById(int id);
        Task<ApiDetailResponse<ApplicantExamScheduleDto>> GetOpenByApplicantId(int id);
        Task<ApiDetailResponse<ApplicantExamScheduleDto>> GetByPaymentId(int id);
        Task<ApiDetailResponse<ApplicantExamScheduleDto>> GetByApplicantId(int id);
        Task<IReadOnlyList<ApplicantExamScheduleDto>> GetScheduedList(int id);
        Task<IReadOnlyList<ApplicantExamScheduleDto>> GetBySchedulesId(List<int> ids);
        Task<IReadOnlyList<ApplicantExamScheduleDto>> GetNoNameList();
        Task<ResultMessageDto> Edit(ApplicantExamScheduleDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ApplicantExamScheduleDto>> GetList();
        Task<List<ExamScheduleDto>> GetExamHistory(int applicantId);
        Task<List<Applicant>> GetApplicantsByExamScheduleIdAsync(int examScheduleId);

        // New method to check if scheduling is allowed based on LicenseTypeId
        Task<bool> CanScheduleExam(int applicantId, int licenseTypeId);
       // Task<IReadOnlyList<ApplicantExamScheduleDto>> GetSchedulesByApplicantIdAndLicenseTypeId(int applicantId, int licenseTypeId);
    }
}
