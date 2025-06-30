using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface IExamDetailService
    {
        Task<ResultMessageDto> Create(ExamDetailDto dto);
        Task<ApiItemResponse<ExamDetailDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamDetailDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExamDetailDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamDetailDto>> GetList();
        Task<IReadOnlyList<ExamDetailDto>> GetListByExamId(int examId);
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
