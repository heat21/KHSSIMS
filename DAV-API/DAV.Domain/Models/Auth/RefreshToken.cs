using System;
using System.Collections.Generic;

namespace DAV.Domain.Models
{
    public partial class RefreshToken
    {
        public int RefreshTokenId { get; set; }
        public string UserName { get; set; } = null!;
        public string TokenId { get; set; } = null!;
        public string TokenRefresh { get; set; } = null!;
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
