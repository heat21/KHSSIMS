using DAV.Client.Models.LMS.ApplicantRegistration;
using DAV.Client.Models.Settings;

namespace DAV.Client.Models.LMS
{
    public class TrainingCenter
    {
        public int TrainingCenterId { get; set; }
        public required string TradeName { get; set; }
        public string? BrandName { get; set; }
        public int TinNo { get; set; }
        public required string ContactPerson { get; set; }
        public required string EmailAddress { get; set; }
        public string? Website { get; set; }
        public string? KebeleName { get; set; }

        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }
        public int KebeleId { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
    }

}
