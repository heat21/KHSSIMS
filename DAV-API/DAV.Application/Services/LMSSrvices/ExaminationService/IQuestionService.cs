using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface IQuestionService
    {
        Task<ResultMessageDto> Create(QuestionDto dto);
        Task<ApiItemResponse<QuestionDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<QuestionDto>> GetById(int id);
        Task<ResultMessageDto> Edit(QuestionDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<QuestionDto>> GetList();
        Task<IReadOnlyList<QuestionDto>> GetMandatoryList();
        Task<IReadOnlyList<QuestionDto>> GetByCategoryLicenseId(int id, Language lang,int licenseTypeId);
        Task<IReadOnlyList<QuestionDto>> GetByLicenseId(Language lang, int licenseTypeId);
        List<Question> GetQuestionsByLanguage(string language);
      // Task Create(SubmitAnswerDto dto);
        // Task<bool> SubmitAnswer(SubmitAnswerDto submitAnswerDto); // New method
    }
}
