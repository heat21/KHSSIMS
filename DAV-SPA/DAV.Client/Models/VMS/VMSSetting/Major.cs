

namespace DAV.Client.Models.VMS.VMSSetting
{
    public class Major
    {
        public int MajorId { get; set; }
        public required string MajorCode { get; set; }
        public string? Code { get; set; }
        public string? LocalLanguageCode { get; set; }
        public required string ServiceType { get; set; }
        public string? LocalLanguageService { get; set; }
        public int Digits { get; set; }
        public string? Prefix { get; set; }
        public bool? HasMinor { get; set; }


    }
}
