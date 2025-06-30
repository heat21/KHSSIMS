using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.Auth
{
    public class User : Auditable
    {
        public required string UserId { get; set; } = Guid.NewGuid().ToString();
        public required string UserName { get; set; } = string.Empty;
        public string FirstName { get; set; } = null!;
        public string MiddleName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public string Password { get; set; } = null!;

        public ICollection<UserRole> Roles { get; set; } = new List<UserRole>();
    }
}
