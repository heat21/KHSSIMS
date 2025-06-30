

namespace DAV.Client.Models.Settings
{
    public class Region
    {
        public int RegionId { get; set; }
        public int CountryId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
