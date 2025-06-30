using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService.Schedule
{
    public interface IExamShiftService
    {
        Task<ResultMessageDto> Create(ExamShiftDto dto);
        Task<ApiItemResponse<ExamShiftDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamShiftDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExamShiftDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamShiftDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
