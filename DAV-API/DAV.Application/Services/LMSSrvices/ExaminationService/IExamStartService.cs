using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface IExamStartService
    {
        Task<ResultMessageDto> Create(ExamStartDto dto);
        Task<ApiItemResponse<ExamStartDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamStartDto>> GetById(int id);
        Task<ApiDetailResponse<ExamStartDto>> GetByApplicantId(int id);
        Task<ResultMessageDto> Edit(ExamStartDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
