using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DAV.Domain.Common;
using System.Security.Claims;
using DAV.Application.Services.VMSServices;

namespace DAV.API.Controllers
{

    public class BaseController : Controller
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
       // private readonly IGlobalOperationLogService _globalOperationLogService;

        public BaseController()
        {
            _httpContextAccessor = new HttpContextAccessor();
        }

        [NonAction]
        public void SetUserClaims()
        {
            var identity = _httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity;

            List<string> permissions = new List<string>();

            foreach (var claim in identity.Claims)
            {
                switch (claim.Type)
                {
                    case "Roles":
                        permissions.Add(claim.Value);
                        UserClaims.Roles = permissions;
                        break;
                    case "UserName":
                        UserClaims.UserName = claim.Value;
                        break;
                    case "FullName":
                        UserClaims.FullName = claim.Value;
                        break;
                    //case "Role":
                    //    UserClaims.Role = claim.Value;
                    //    break;
                    case "UserId":
                        UserClaims.UserId = claim.Value;
                        break;
                    default:
                        break;

                }
            }
        }
    }
}
