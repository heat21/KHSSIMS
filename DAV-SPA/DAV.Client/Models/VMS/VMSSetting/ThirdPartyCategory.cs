
namespace DAV.Client.Models.VMS.VMSSetting
{
    public class ThirdPartyCategory
    {
        public int ThirdPartyCategoryId { get; set; }
        public required string CategoryCode { get; set; }
        public required string CategoryDescription { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
