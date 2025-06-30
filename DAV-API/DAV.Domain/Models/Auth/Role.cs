using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.Auth
{
    public class Role
    {
        public string RoleId { get; set; } = Guid.NewGuid().ToString();
        public string Category { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public ICollection<UserRole> Users { get; set; } = new List<UserRole>();
    }
}
