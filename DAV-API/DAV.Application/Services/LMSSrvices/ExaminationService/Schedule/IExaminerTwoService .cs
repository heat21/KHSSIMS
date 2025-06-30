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
    public interface IExaminerService
    {
        Task<ResultMessageDto> Create(ExaminerDto dto);
        Task<ApiItemResponse<ExaminerDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExaminerDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExaminerDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExaminerDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
