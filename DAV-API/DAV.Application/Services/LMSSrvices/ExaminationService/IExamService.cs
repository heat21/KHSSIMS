using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS.VMSSetting;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.LMS.Examination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface IExamService
    {
        Task<ResultMessageDto> Create(ExamDto dto);
        Task<ApiItemResponse<ExamDto>> GetAll(Pageable pageable);
      
        Task<ApiDetailResponse<ExamDto>> GetById(int id);
        Task<ApiDetailResponse<ExamDto>> GetApplicantExamByScheduleId(int applicantId,int scheduleid);
        Task<ApiDetailResponse<ExamDto>> GetApplicantCreatedExamByScheduleId(int applicantId, int scheduleid);
        Task<ApiDetailResponse<ExamDto>> GetApplicantTrialExamByScheduleId(int applicantId);
        Task<ApiDetailResponse<ExamDto>> GetApplicantCreatedTrialExamByScheduleId(int applicantId, int scheduleid);
        Task<IReadOnlyList<ExamDto>> GetApplicantExamByLicenseTypeId(int applicantId, int licenseType);
        Task<ApiDetailResponse<ExamDto>> GetPassExamByLicenseTypeId(int applicantId, int licenseType);
        Task<IReadOnlyList<ExamDto>> GetLastPassExamById(int applicantId);
        Task<IReadOnlyList<ExamDto>> GetAllFailExamById(int applicantId);
        Task<List<ExamDto>> GetApplicantExamHistoryAsync(int applicantId);

        Task<List<ExamDto>>GetFiltered(ExamResultSearchDto searchDto);
		Task<List<ExamDto>>GetExamByDateRange(DateTime from, DateTime to);

		Task<ApiDetailResponse<ExamDto>> GetByApplicantId(int id);
        Task<ResultMessageDto> Edit(ExamDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamDto>> GetList();
        Task<IReadOnlyList<ExamDto>> GetApprovedList();
        Task<IReadOnlyList<ExamDto>> GetRealExamList();
        Task<ApiDetailResponse<List<ExamDto>>> GetPendingRequests();
        Task<SuccessResponse<ExamDto>> ApproveExam(int examId);
		Task<List<ExamDto>> GetAllExams();
        Task<List<Exam>> GetExamsByApplicantIdAsync(int applicantId);

    }
}
