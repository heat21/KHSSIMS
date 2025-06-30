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
    public interface IExamSettingService
    {
        Task<ResultMessageDto> Create(ExamSettingDto dto);
        Task<ApiItemResponse<ExamSettingDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamSettingDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExamSettingDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamSettingDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
