using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Common.Pagination;
using DAV.Domain.ReadModel;

namespace DAV.Application.Services.AuthServices
{
    public interface IUserService
    {
        Task<ResultMessageDto> Create(UserRegisterDto userDto);
        Task<ApiItemResponse<UserReadModel>> GetAll(Pageable pageable);
        Task<List<UserReadModel>> GetAllRaw();
        Task<UserReadModel> GetByUserName(string username);
        Task<ResultMessageDto> Edit(UserEditDto dto);
        //Task<ResultMessageDto> Delete(string username);
        Task<ResultMessageDto> Lock(string username);
        Task<ResultMessageDto> Unlock(string username);
        Task<ResultMessageDto> ChangePassword(string username, string oldPass, string password);
        Task<ResultMessageDto> ResetPassword(string username, string newPass);
    }
}
