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
using DAV.Application.Dtos.SIMS.Assessment;
using DAV.Domain.Models.SIMS.Assessment;

namespace DAV.Application.Services.SIMS.StudentBio
{
    public interface IStudentAssessmentScoreService
    {
        Task<ResultMessageDto> Create(StudentAssessmentScoreDto dto);
        Task<ApiItemResponse<StudentAssessmentScoreDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<StudentAssessmentScoreDto>> GetById(int id);
        Task<ResultMessageDto> Edit(StudentAssessmentScoreDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<StudentAssessmentScoreDto>> GetList();
        Task<List<StudentScoreDto>> GetStudentsForAssessmentAsync(int assessmentId);
        Task<ResultMessageDto> SaveStudentScoresAsync(List<StudentAssessmentScoreDto> scores);

    }
}
