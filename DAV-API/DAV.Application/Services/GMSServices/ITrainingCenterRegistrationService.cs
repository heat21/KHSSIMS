using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Application.Dtos.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common.Pagination;

namespace DAV.Application.Services.GMSServices
{
    public interface ITrainingCenterRegistrationService
    {
        Task<ResultMessageDto> Create(TrainingCenterRegistrationDto dto);
        Task<ApiItemResponse<TrainingCenterRegistrationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<TrainingCenterRegistrationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(TrainingCenterRegistrationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<TrainingCenterRegistrationDto>> GetList();
        Task<ApiItemResponse<TrainingCenterRegistrationDto>> GetAll(Pageable pageable, string? licencetype, string? phonenumber, string? name);

        //ApiDetailResponse<List<LookUpReadModel>> GetInspectionInsti
    }
}