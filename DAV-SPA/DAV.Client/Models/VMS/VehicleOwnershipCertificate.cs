using DAV.Client.Models.Settings;
using Models.VMS;
using System.ComponentModel.DataAnnotations;
using System;
using System.Text.Json.Serialization;
namespace Models.VMS
{
    public class VehicleOwnershipCertificate
    {
        public int VehicleOwnershipCertificateId { get; set; }

        [Required]
        public string OwnershipNumber { get; set; } = string.Empty;

        public string? OrderNumber { get; set; }

        [Required(ErrorMessage = "Issue Date is required.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        public int? MajorId { get; set; } = 0;
        public int? PlateNumberIssuanceId { get; set; } = 0;
        public int? VehicleTypeId { get; set; } = 0;
        public int? ServiceTypeId { get; set; } = 0;
        public int? VehiclePlateCategoryId { get; set; } = 0;
        public int? OwnerId { get; set; } = 0;


        public int VehicleRegistrationId { get; set; }

        public int? VehicleModelId { get; set; } = 0;
        public int VehicleInspectionId { get; set; } = 0;
        public int? CountryMadeId { get; set; } = 0;
        public string? ServiceNumber { get; set; } = null;

        public int? LetterHeaderId { get; set; } = 0;
        public int? CountryId { get; set; } = 0;
        public int? RegionId { get; set; } = 0;
        public int? ZoneId { get; set; } = 0;
        public int? WeredaId { get; set; } = 0;
        public int? KebeleId { get; set; } = 0;
        public int? BodyTypeId { get; set; } = 0;
        public string? CreatedBy { get; set; } = string.Empty;
        public bool IsPrintApproved { get; set; }

        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }


        public bool IsCertificateLost { get; set; }
        public string? LetterNumber { get; set; }
        public DateTime? LetterAcceptedDate { get; set; }

        public LetterReciever? LetterReciever { get; set; }
        public int? LetterAcceptedDateDay { get; set; }
        public int? LetterAcceptedDateMonth { get; set; }
        public int? LetterAcceptedDateYear { get; set; }



    }

    public class LibreLost
    {
        public bool IsCertificateLost { get; set; }
        public string? LetterNumber { get; set; }
        public DateTime? LetterAcceptedDate { get; set; }

        public LetterReciever? LetterReciever { get; set; }


    }
}