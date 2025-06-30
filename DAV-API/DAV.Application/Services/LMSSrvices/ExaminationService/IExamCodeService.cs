using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface IExamCodeService
    {
        Task<ResultMessageDto> Create(ExamCodeDto dto);
        Task<ApiItemResponse<ExamCodeDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamCodeDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExamCodeDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamCodeDto>> GetList();
    }
}
