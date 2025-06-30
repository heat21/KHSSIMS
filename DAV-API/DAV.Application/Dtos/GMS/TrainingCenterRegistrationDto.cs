using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.GMS
{
    public class TrainingCenterRegistrationDto : AuditableDto
    {
        public int TrainingCenterRegistrationId { get; set; }
        public required string TrainingCenterName { get; set; } = string.Empty;
        public required string LocalLanguageTrainingCenterName { get; set; } = string.Empty;
        public string? POBox { get; set; }
        public string? Website { get; set; }
        public string? EmailAddress { get; set; } = string.Empty;
        public string? PhoneNumber1 { get; set; } = string.Empty;
        public string? SecondaryPhoneNumber { get; set; }
        public string? Fax { get; set; }
        public string? BrandName { get; set; }
        public string? TCFile { get; set; }

        public string? TinNo { get; set; }
        public string? Remark { get; set; }
        public bool? IsApproved { get; set; }
        public required string AllowedLicenseType { get; set; }
        public int? Material { get; set; }
        public int ManPower { get; set; }        
        public int? AreaofWork { get; set; }

        // public required string AreaofWork { get; set; }
        public int? PointFrom100 { get; set; }
        public int? LetterHeaderId { get; set; }
        //public string? GarageFile { get; set; }
        public int CountryId { get; set; }
        public int RegionId { get; set; }
        public int ZoneId { get; set; }
        public int WeredaId { get; set; }
        public string? KebeleName { get; set; }
        public DateTime InspectionDate { get; set; }
        // New relationship: Multiple InspectorTechnicians can be selected
        //public virtual ICollection<TrainingCenterFileAttachmentDto> FileAttachments { get; set; }
    }


}