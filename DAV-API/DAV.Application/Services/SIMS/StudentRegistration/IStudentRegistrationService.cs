using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentRegistration;
using DAV.Application.Dtos.SIMS.StudentRegistration;
using DAV.Application.Dtos.KSHSMSCourseRelated;

namespace DAV.Application.Services.SIMS.StudentBio
{
    public interface IStudentRegistrationService
    {
        Task<ResultMessageDto> Create(StudentRegistrationDto dto);
        Task<ApiItemResponse<StudentRegistrationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<StudentRegistrationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(StudentRegistrationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<StudentRegistrationDto>> GetList();
        Task<ApiSingleItemResponse<StudentSearchResultDto>> GetStudentForRegistration(int id);
    }
}
