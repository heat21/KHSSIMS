using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.GMS;

namespace DAV.Application.Services.GMSServices
{
    public interface ITrainingCenterFileAttachmentService
    {
        Task<ResultMessageDto> Create(TrainingCenterFileAttachmentDto dto);
        Task<ApiItemResponse<TrainingCenterFileAttachmentDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<TrainingCenterFileAttachmentDto>> GetById(int id);
        Task<ResultMessageDto> Edit(TrainingCenterFileAttachmentDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<TrainingCenterFileAttachmentDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetInspectionInsti
    }
}
