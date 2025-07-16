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
    public interface ITeacherService
    {
        Task<ResultMessageDto> Create(TeacherDto dto);
        Task<ApiItemResponse<TeacherDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<TeacherDto>> GetById(int id);
        Task<ResultMessageDto> Edit(TeacherDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<TeacherDto>> GetList();
		//Task<List<StudentAssessmentScoreDto>> GetAssessmentScoreSheet(int assessmentId);
		//Task<ResultMessageDto> SubmitAssessmentScores(List<StudentAssessmentScoreDto> scores);

	}
}
