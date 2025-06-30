using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Auth
{
    public class LoginResponse
    {
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public List<string>? Roles { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        //public bool IsActive { get; set; }

        // TODO: Remove this property after creating awarness about the new password strength policy.
        /// <summary>
        /// Temporary login related woraning message.
        /// </summary>
        public string? LoginWarningMessage { get; set; }
    }
}
