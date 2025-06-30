using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.LMS.ExaminationDtos;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Repositories;
using DAV.Domain.Repositories.LMS.Examination;
using DAV.Infrastructure.Utility.Pagination.Extensions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Infrastructure.Persistence.Repositories.LMS.Examination
{

    public interface IExamPlaceService
    {
        Task<ResultMessageDto> Create(ExamPlaceDto dto);
        Task<ApiItemResponse<ExamPlaceDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<ExamPlaceDto>> GetById(int id);
        Task<ResultMessageDto> Edit(ExamPlaceDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<ExamPlaceDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
    }
}

