using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface IPracticalExamService
    {
        Task<ResultMessageDto> Create(PracticalExamDto dto);
        Task<ApiItemResponse<PracticalExamDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<PracticalExamDto>> GetById(int id);
        Task<IReadOnlyList<PracticalExamDto>> GetLastPassExamById(int applicantId);
        Task<PracticalExamDto> GetLastByApplicantiId(int applicantId);
        //Task<ApiDetailResponse<PracticalExamDto>> GetApplicantExamByScheduleId(int applicantId,int scheduleid);
        Task<ApiDetailResponse<PracticalExamDto>> GetByApplicantId(int id);
        Task<ApiDetailResponse<PracticalExamDto>> GetPassByApplicantId(int id);
        Task<ResultMessageDto> Edit(PracticalExamDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<PracticalExamDto>> GetList();
        Task<List<PracticalExamDto>> GetFiltered(PracticaSearchDto searchDto);
        Task<List<PracticalExamDto>> GetExamByDateRange(DateTime from, DateTime to);
        Task<IReadOnlyList<PracticalExamDto>> GetListS();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
        Task<ApiDetailResponse<PracticalExamDto>> GetPassExamByLicenseTypeId(int applicantId, int licenseType);
		Task<List<PracticalExamDto>> GetAllExams();
        Task<List<PracticalExamDto>> GetPracticalExamsByApplicantIdAsync(int applicantId);
    }
}
