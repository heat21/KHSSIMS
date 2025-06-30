using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.LMS;
using DAV.Domain.Common.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Services.LMSSrvices;

public interface ITrainingCenterService
{
    Task<ResultMessageDto> Create(TrainingCenterDto dto);
    Task<ApiItemResponse<TrainingCenterDto>> GetAll(Pageable pageable);
    Task<ApiDetailResponse<TrainingCenterDto>> GetById(int id);
    Task<ResultMessageDto> Edit(TrainingCenterDto dto);
    Task<ResultMessageDto> Delete(int id);
    Task<IReadOnlyList<TrainingCenterDto>> GetList();
    //ApiDetailResponse<List<LookUpReadModel>> GetAccidentCauses(string language);
}
