using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.SIMS.StudentBio;

namespace DAV.Application.Services.SIMS.StudentBio
{
    public interface IStudentBioDocumentService
    {
        Task<ResultMessageDto> Create(StudentBioDocumentDto dto);
        Task<ApiItemResponse<StudentBioDocumentDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<StudentBioDocumentDto>> GetById(int id);
        Task<ResultMessageDto> Edit(StudentBioDocumentDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<StudentBioDocumentDto>> GetList();
    }
}
