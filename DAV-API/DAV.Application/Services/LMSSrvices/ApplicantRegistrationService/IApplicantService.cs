using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos;
using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using System.Linq.Expressions;

namespace DAV.Application.Services.LMSServices.ApplicantRegistrationService
{
	public interface IApplicantService
	{
		Task<ResultMessageDto> Create(ApplicantDto dto);
		Task<ApiItemResponse<ApplicantDto>> GetAll(Pageable pageable);
		Task<ApiDetailResponse<ApplicantDto>> GetById(int id);
		Task<ResultMessageDto> Edit(ApplicantDto dto);
		Task<ResultMessageDto> Delete(int id);
		Task<IReadOnlyList<ApplicantDto>> GetList();
		Task<IReadOnlyList<ApplicantDto>> GetScheduedList(List<int> ids);
		Task<IReadOnlyList<ApplicantDto>> GetListById(int id);
		Task<IReadOnlyList<ApplicantDto>> GetByLicenseTypeId(int licenseTypeid);
		Task<IReadOnlyList<ApplicantDto>> GetByCenterId(int centerid);
		ExamStartDto StartExam(int applicantId, string language);
		Task<List<ApplicantDto>> GetFiltered(ApplicantSearchDto searchDto);
		Task<bool> IsRegistrationNumberUniqueAsync(string firstName, string middleName, string lastName, string phoneNumber, int licenseTypeId);
		Task<IReadOnlyList<ApplicantDto>> GetListS();

		// Add the FindAsync method to search based on a predicate
		
	}
}
