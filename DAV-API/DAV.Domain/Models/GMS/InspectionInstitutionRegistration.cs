using DAV.Domain.Common;
using DAV.Domain.Models.Auth;
using DAV.Domain.Models.GMSSetting;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.GMS
{
    public class InspectionInstitutionRegistration : Auditable
    {
        public int InspectionInstitutionRegistrationId { get; set; }
        public required string InspectionInstitutionName { get; set; } = string.Empty;
        public required string LocalLanguageInspectionInstitutionName { get; set; } = string.Empty;
        public string? POBox { get; set; }
        public string? Website { get; set; }
        public string? EmailAddress { get; set; } = string.Empty;
        public string? PhoneNumber1 { get; set; } = string.Empty;
        public string? SecondaryPhoneNumber { get; set; }
        public string? Fax { get; set; }
        public string? BrandName { get; set; }
        public string? TinNo { get; set; }
        public string? Remark { get; set; }
        public bool? IsApproved { get; set; }
        public required string GarageType { get; set; }
        public required int Material { get; set; }
        public required int ManPower { get; set; }
        public required int AreaofWork { get; set; }
        public int? PointFrom100 { get; set; }
        public int? LetterHeaderId { get; set; }
        public string? GarageFile { get; set; }
        public int CountryId { get; set; }
        public DateTime InspectionDate { get; set; } 

        public int RegionId { get; set; }

        public int ZoneId { get; set; }
        
        public int WeredaId { get; set; }
        public string? KebeleName { get; set; }
        // New relationship: Multiple InspectorTechnicians can be selected
        public virtual ICollection<GarageFileAttachment> FileAttachments { get; set; }

    }
    public class GarageFileAttachment
    {
        public int GarageFileAttachmentId { get; set; } = 0;
        public AttachmentDocumentType AttachmentDocumentTypes { get; set; }
        public required string FilePath { get; set; } = string.Empty;
        public required string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? ContentType { get; set; }


        public int InspectionInstitutionRegistrationId { get; set; }
        public virtual required InspectionInstitutionRegistration InstitutionRegistration { get; set; }
    }



    public enum AttachmentDocumentType
    {
        ManPowerDocument,
        AreaOfWorkDocument,
        MaterialDocument,
        OtherDocumentDocument
    }
}
