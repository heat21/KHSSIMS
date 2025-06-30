namespace DAV.Client.Models.Auth
{
	public class RefreshToken
	{
		public string UserName { get; set; } = default!;
		public string TokenId { get; set; } = default!;
		public string RefreshTokenId { get; set; } = default!;
	}
}
