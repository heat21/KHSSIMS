

namespace DAV.Client.Models.Settings
{
    public class Country //: Auditable
    {
        public int CountryId { get; set; }
        public String? CountryCode { get; set; }
        public string? NationalityCode { get; set; }
        public string? CountryDescription { get; set; }
        public string? CountryLocalLanguageDescription { get; set; }
        public string? NationalityDescription { get; set; }
        public string? NationalityLocalLanguageDescription { get; set; }

    }
}
