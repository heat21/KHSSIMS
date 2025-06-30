using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ExaminationDtos.ScheduleDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Client.Models.LMS.Examination;

namespace DAV.Application.Services.LMSSrvices.ExaminationService.Schedule
{
    public interface IExaminerTwoService
    {
        Task<ResultMessageDto> Create(ExaminerTwoDto dto);
        Task<ApiItemResponse<ExaminerTwoDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExaminerTwoDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExaminerTwoDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExaminerTwoDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
