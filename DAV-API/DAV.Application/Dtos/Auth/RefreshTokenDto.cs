
namespace DAV.Application.Dtos.Auth
{
    public class RefreshTokenDto
    {
        //public int Id { get; set; }
        public string UserName { get; set; } = default!;
        public string TokenId { get; set; } = default!;
        public string RefreshTokenId { get; set; } = default!;
        //public DateTime ExpirationDate { get; set; }
        //public bool IsActive { get; set; }
    }
}
