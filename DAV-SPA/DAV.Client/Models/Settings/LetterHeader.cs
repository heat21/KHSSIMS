using Microsoft.AspNetCore.Components.Forms;

namespace DAV.Client.Models.Settings
{
	public class LetterHeader
	{
        public int LetterHeaderId { get; set; }
        public required string Title { get; set; }
        public required string SubTitle { get; set; }
        public required string LocalLanguageTitle { get; set; }
        public required string LocalLanguageSubTitle { get; set; }
        public string? PhysicalAddress { get; set; }
        public string? ZipCode { get; set; }
        public string? Fax { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? WebsiteUrl { get; set; }
        public string Logo { get; set; } // url
		public string? ManagerSignature { get; set; }

		public IBrowserFile? LogoFile { get; set; }
		public IBrowserFile? ManagerSignatureFile { get; set; }
	}
}
