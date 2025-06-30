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
    public interface IQuestionCategoryService
    {
        Task<ResultMessageDto> Create(QuestionCategoryDto dto);
        Task<ApiItemResponse<QuestionCategoryDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<QuestionCategoryDto>> GetById(int id);
        Task<ResultMessageDto> Edit(QuestionCategoryDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<QuestionCategoryDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
