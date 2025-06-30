using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;

namespace DAV.Application.Services.VMSServices
{
    public interface IPlateNumberReturnService
    {
        Task<ResultMessageDto> Create(PlateNumberReturnDto dto);
        Task<ApiItemResponse<PlateNumberReturnDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<PlateNumberReturnDto>> GetById(int id);
        Task<ResultMessageDto> Edit(PlateNumberReturnDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<PlateNumberReturnDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetPlateNumberReturn(string language);
    }
}