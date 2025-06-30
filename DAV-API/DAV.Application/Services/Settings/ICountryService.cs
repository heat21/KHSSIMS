using DAV.Application.Common.ApiResponse;
using DAV.Application.Common;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models;
using DAV.Application.Dtos;
using DAV.Domain.ReadModel;
using DAV.Application.Dtos.VMS;
using DAV.Application.Dtos.Settings;

namespace DAV.Application.Services.Settings
{
    public interface ICountryService
    {
        Task<ResultMessageDto> Create(CountryDto dto);
        Task<ApiItemResponse<CountryDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<CountryDto>> GetById(int id);
        Task<ResultMessageDto> Edit(CountryDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<CountryDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetCountry(string language);
    }
}