using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;

namespace DAV.Application.Services.AuthServices
{
    public interface IAuthenticationService
    {
        Task<ApiDetailResponseNullable<LoginResponse>> Login(string username, string password);

        Task<ApiDetailResponseNullable<LoginResponse>> RefreshToken(RefreshTokenDto dto);

        Task<ResultMessageDto> LogoutAsync(string userId);
    }
}
