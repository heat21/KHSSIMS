

namespace DAV.Client.Models.Settings
{
    public class Zone
    {
        public int ZoneId { get; set; }
		public int RegionId { get; set; }
		public string? ZoneCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }

    }
}
