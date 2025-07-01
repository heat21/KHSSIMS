using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Application.Dtos.SIMS.StudentRegistration;

namespace DAV.Application.Services.SIMS.StudentBio
{
    public interface IStudentReAdmissionService
    {
        Task<ResultMessageDto> Create(StudentReAdmissionDto dto);
        Task<ApiItemResponse<StudentReAdmissionDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<StudentReAdmissionDto>> GetById(int id);
        Task<ResultMessageDto> Edit(StudentReAdmissionDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<StudentReAdmissionDto>> GetList();
    }
}
