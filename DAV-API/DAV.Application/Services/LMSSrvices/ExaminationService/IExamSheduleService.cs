using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices.ExaminationService
{
    public interface IExamScheduleService
    {
        Task<ResultMessageDto> Create(ExamScheduleDto dto);
        Task<ApiItemResponse<ExamScheduleDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamScheduleDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExamScheduleDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamScheduleDto>> GetList();
        Task<List<ExamScheduleDto>> GetByShiftId(int shiftId);
        Task<List<ExamScheduleDto>> GetByExamPlaceId(int PlaceId);
		Task<IEnumerable<ExamSchedule>> GetByExamTypeAsync(ExamType examType);
        Task<List<ExamScheduleDto>> GetFiltered(ExamScheduleSearchDto searchDto);
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}
