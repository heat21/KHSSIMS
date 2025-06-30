using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS
{
    public class VehicleOwnershipCertificateDto : AuditableDto
    {

        
            public int VehicleOwnershipCertificateId { get; set; }

            [Required]
            public string OwnershipNumber { get; set; } = string.Empty;

            public string? OrderNumber { get; set; }

            [Required]
            public DateTime IssueDate { get; set; } = DateTime.Now;

            public int? MajorId { get; set; }
            public int? PlateNumberIssuanceId { get; set; }
            public int? VehicleTypeId { get; set; }
            public int? ServiceTypeId { get; set; }
            public int? VehiclePlateCategoryId { get; set; }
            public int? OwnerId { get; set; }

            [Required]
            public int VehicleRegistrationId { get; set; }

            public int? VehicleModelId { get; set; }
            public int VehicleInspectionId { get; set; }
            public int? CountryMadeId { get; set; }

        public  string? ServiceNumber { get; set; }
        public int? LetterHeaderId { get; set; }
        public int? CountryId { get; set; }
        public int? RegionId { get; set; }
        public int? ZoneId { get; set; }
        public int? WeredaId { get; set; }
        public int? KebeleId { get; set; }
        public int? BodyTypeId { get; set; }
        public bool IsPrintApproved { get; set; }
        public bool IsCertificateLost { get; set; } 
        public string? LetterNumber { get; set; }
        public DateTime? LetterAcceptedDate { get; set; }

        public LetterReciever? LetterReciever { get; set; }




    }
   

}
