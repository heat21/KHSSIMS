using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface ISubmitAnswerService
    {
        Task<ResultMessageDto> Create(ExamAnswerDto dto);
        Task<ApiItemResponse<ExamAnswerDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamAnswerDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExamAnswerDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamAnswerDto>> GetList();
        Task<IReadOnlyList<ExamAnswerDto>> GetMandatoryList();
        // Task<bool> SubmitAnswer(SubmitAnswerDto submitAnswerDto); // New method
    }
}
