using DAV.Application.Helpers;
using Microsoft.IdentityModel.Tokens;
using DAV.Application.Common;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Repositories.Auth;
using DAV.Infrastructure.Utility;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DAV.Application.Common.ApiResponse;

namespace DAV.Application.Services.AuthServices
{
    public class AuthenticationService : IAuthenticationService
    {

        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public AuthenticationService(IUserRepository userRepository, IRefreshTokenRepository refreshTokenRepository)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<ApiDetailResponseNullable<LoginResponse>> Login(string username, string password)
        {
            var user = await _userRepository.GetUserByUsername(username);
            if (user == null)
            {
                return new ApiDetailResponseNullable<LoginResponse>(null, false, "Username or password not correct");
                //throw new Exception("Username or password not correct");
            }
            bool verified = BCrypt.Net.BCrypt.Verify(password, user.Password);
            if (!verified)
            {
                return new ApiDetailResponseNullable<LoginResponse>(null, false, "Username or password not correct");
                //throw new Exception("Username or password not correct");
            }
            if (user.IsLocked == true)
            {
                //throw new Exception("Account is locked ");
                return new ApiDetailResponseNullable<LoginResponse>(null, false, "Account is locked");
            }
            if (user.IsDeleted)
            {
                //throw new Exception("Account is deleted");
                return new ApiDetailResponseNullable<LoginResponse>(null, false, "Account is deleted");
            }
            var refreshToken = TokenHelper.GenerateRefreshToken(username);
            var token = TokenHelper.GenerateToken(user, username);
            var result = TokenHelper.SetLoginResponse(user, username, token, refreshToken);

            // TODO: temporary 
            bool hasLowerCase = password.Any(char.IsLower);
            bool hasUpperCase = password.Any(char.IsUpper);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecialCharacter = password.Any(ch => !char.IsLetterOrDigit(ch));
            if (!hasLowerCase || !hasUpperCase || !hasDigit || !hasSpecialCharacter)
            {
                result.LoginWarningMessage = "You are using a weak password. We recommend you to change it.";
            }
            //return result;
            return new ApiDetailResponseNullable<LoginResponse>(result, true, null);
        }

        public Task<ResultMessageDto> LogoutAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public async Task<ApiDetailResponseNullable<LoginResponse>> RefreshToken(RefreshTokenDto dto)
        {
            //var result = new LoginResponse();
            var refreshTokenHandler = new JwtSecurityTokenHandler();
            var securityToken = (JwtSecurityToken)refreshTokenHandler.ReadToken(dto.TokenId);
            //var username = securityToken.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
            // claim type set as 'unique_name' when it is set to ClaimTypes.Name
            var username = securityToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "unique_name")?.Value;
            if (username is null || username != dto.UserName)
            {
                //throw new UnauthorizedAccessException("Access denied");
                return new ApiDetailResponseNullable<LoginResponse>(null, false, "Access Denied");
            }
            var user = await _userRepository.GetUserByUsername(username ?? string.Empty);
            if (user == null)
            {
                //throw new UnauthorizedAccessException("Access denied");
                return new ApiDetailResponseNullable<LoginResponse>(null, false, "Access Denied");
            }

            var refreshToken = TokenHelper.GenerateRefreshToken(username);
            var token = TokenHelper.GenerateToken(user, username);
            var result = TokenHelper.SetLoginResponse(user, username, token, refreshToken);
            //return result;
            return new ApiDetailResponseNullable<LoginResponse>(result, true, "Access Denied");
        }
    }
}
