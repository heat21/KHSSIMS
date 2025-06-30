using Microsoft.IdentityModel.Tokens;
using DAV.Application.Dtos.Auth;
using DAV.Infrastructure.Utility;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DAV.Domain.Models.Auth;

namespace DAV.Application.Helpers
{
    public class TokenHelper
    {
        public static string GenerateToken(User user, string username)
        {
            var issuer = ManageAppSetting.AppSetting["Jwt:Issuer"];
            var audience = ManageAppSetting.AppSetting["Jwt:Audience"];
            var key = Encoding.ASCII.GetBytes(ManageAppSetting.AppSetting["Jwt:Key"]);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name,username),
                    //new Claim("UserName", username),
                    //new Claim("Role", user.UserType.UserTypeName),
                    //new Claim("FullName", user.FirstName + " " + user.MiddleName +  " " + user.LastName),

                 }),
                Expires = DateTime.UtcNow.AddMinutes(30),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature)
            };

            //Add Permission
            var claims = new List<Claim>();

            foreach (var userRole in user.Roles)
            {
                if (userRole.Role != null)
                {
                    claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
                }
            }
            tokenDescriptor.Subject.AddClaims(claims);

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            var jwtToken = tokenHandler.WriteToken(token);
            var stringToken = tokenHandler.WriteToken(token);

            return stringToken;
        }

        public static LoginResponse SetLoginResponse(User user, string username, string token, string refreshToken)
        {
            var permissions = new List<string>();
            foreach (var item in user.Roles)
            {
                var role = item.Role;
                if(role != null)
                {
                    permissions.Add(role.Name);
                }
            }
            var result = new LoginResponse
            {
                UserId = user.UserId,
                UserName = username,
                FirstName = user.FirstName,
                MiddleName = user.MiddleName,
                LastName = user.LastName,
                FullName = $"{user.FirstName} {user.MiddleName} {user.LastName}",
                Roles = permissions,
                Token = token,
                RefreshToken = refreshToken,
            };

            return result;
        }

        public static string GenerateRefreshToken(object userName)
        {
            var randomNumber = new byte[32];
            using (var randomNumberGenerator = RandomNumberGenerator.Create())
            {
                randomNumberGenerator.GetBytes(randomNumber);
                string refreshToken = Convert.ToBase64String(randomNumber);
                return refreshToken;
            }
        }
    }
}
