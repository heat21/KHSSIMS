using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Common.Pagination;
using DAV.Domain.ReadModel;

namespace DAV.Application.Services.AuthServices
{
    public interface IRoleService
    {
        Task<ApiItemResponse<RoleReadModel>> GetAll(Pageable pageable);
        Task<List<RoleReadModel>> GetAllRaw();
        Task<RoleReadModel> GetByName(string name);
        Task<ResultMessageDto> Create(RoleEditDto dto);
        Task<ResultMessageDto> Seed();
        Task<ResultMessageDto> Edit(RoleEditDto dto);
        Task<ResultMessageDto> Delete(string name);
    }
}
