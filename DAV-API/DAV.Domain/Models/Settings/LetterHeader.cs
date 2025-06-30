using DAV.Domain.Common;

namespace DAV.Domain.Models.Settings
{
    public class LetterHeader:Auditable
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
        public string Logo { get; set; }
		public string? ManagerSignature { get; set; }
	}
}
