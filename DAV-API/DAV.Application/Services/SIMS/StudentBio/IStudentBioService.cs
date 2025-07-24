using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBio;

namespace DAV.Application.Services.SIMS.StudentBio
{
    public interface IStudentBioService
    {
        Task<ResultMessageDto> Create(StudentBioDto dto);
        Task<ApiItemResponse<StudentBioDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<StudentBioDto>> GetById(int id);
        Task<ResultMessageDto> Edit(StudentBioDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<StudentBioDto>> GetList();
        Task<IReadOnlyList<StudentBioDto>> GetListById(int id);
        //Task<List<StudentBioDto>> GetUnassignedByGradeLevelAsync(int gradeLevel);
    }
}
