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
    public interface ILetterRequestingRegistrationService
    {
        Task<ResultMessageDto> Create(LetterRequestingRegistrationDto dto);
        Task<ApiItemResponse<LetterRequestingRegistrationDto>> GetAll(Pageable pageable);
        Task<ApiDetailResponse<LetterRequestingRegistrationDto>> GetById(int id);
        Task<ResultMessageDto> Edit(LetterRequestingRegistrationDto dto);
        Task<ResultMessageDto> Delete(int id);
        Task<IReadOnlyList<LetterRequestingRegistrationDto>> GetList();
        //ApiDetailResponse<List<LookUpReadModel>> GetLetterRequestingRegistration(string language);
    }
}