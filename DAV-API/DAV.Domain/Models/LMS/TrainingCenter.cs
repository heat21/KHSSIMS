using DAV.Domain.Common;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.Settings;
using System.ComponentModel.DataAnnotations;

namespace DAV.Domain.Models.LMS
{
    public class TrainingCenter : Auditable
    {
        public int TrainingCenterId { get; set; }
        public required string TradeName { get; set; }
        public string? BrandName { get; set; }
        public int TinNo { get; set; }
        public required string ContactPerson { get; set; }
        public required string EmailAddress { get; set; }
        public string? Website { get; set; }
        public int CountryId { get; set; }
        public int RegionId { get; set; }
       
        public int ZoneId { get; set; }
      
        public int WeredaId { get; set; }
     
        public int? KebeleId { get; set; }
        public string? KebeleName { get; set; }



    }



}
