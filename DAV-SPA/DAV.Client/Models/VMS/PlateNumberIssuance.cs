using System;
using System.ComponentModel.DataAnnotations;
using DAV.Client.Models.VMS.VMSSetting;
using DAV.Client.Models.VMS;
using System.ComponentModel.DataAnnotations;
using System;
using System.Text.Json.Serialization;
namespace Models.VMS
{
    public class PlateNumberIssuance
    {
        public int PlateNumberIssuanceId { get; set; }

        [Required]
        public PlateState? PlateState { get; set; }

        [Required]
        [StringLength(20)]
        public string PlateNumber { get; set; }

        [Required]
        public DateTime PlateNumberIssuanceDate { get; set; }

        [Required]
        public DateTime PlateNumberReturnDate { get; set; }

        public string? FullPlateNumber { get; set; }

        public DateTime? ActualPlateNumberReturnDate { get; set; }

        public string? ReceivedBy { get; set; }

        public string? ReturnedBy { get; set; }

        [Required]
        public bool IsReturned { get; set; }

        [Required]
        public bool IsTemporary { get; set; }

        public string? ServiceNumber { get; set; }
        public int VehicleInspectionId { get; set; }

        // Relationships
        [Required]
        public int MajorId { get; set; }

        public int VehicleRegistrationId { get; set; }

        [Required]
        public int VehiclePlateCategoryId { get; set; }

        [Required]
        public int PlateSizeId { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }
        public bool IsChanginingPlate { get; set; }


        public bool IsPlateLost { get; set; }
        public string? LetterNumber { get; set; }
        public DateTime? LetterAcceptedDate { get; set; }

        public LetterReciever? LetterReciever { get; set; }
        public TypeofPlateLost? TypeofPlateLost { get; set; }

        public int? LetterAcceptedDateDay { get; set; }
        public int? LetterAcceptedDateMonth { get; set; }
        public int? LetterAcceptedDateYear { get; set; }


    }
    public enum LetterReciever
    {
        PressCompany,
        Notice,
        publicServiceproduction


    }
    public enum TypeofPlateLost
    {
        Front,
        Rare,
        Both

    }

    public enum PlateState
    {
        PlateIssuance,
        PlateReturn
    }
    public class VehicleRegistrationSearchesDto
    {
        public int? VehicleRegistrationId { get; set; }
        public string? ChassisNumber { get; set; }
        public string? EngineNumber { get; set; }
        public DateTime? EntryDate { get; set; }
        public string? FristName { get; set; }
        public string? LocalLanguageFristName { get; set; }
        public string? KebeleName { get; set; }
        public string? FullPlateNumber { get; set; }
        public string? PlateNumber { get; set; }
        public string? CreatedBY { get; set; }

        // Add other search parameters as needed
    }
    public class PlateLost
    {
        public bool IsPlateLost { get; set; }
        public string? LetterNumber { get; set; }
        public DateTime? LetterAcceptedDate { get; set; }

        public LetterReciever? LetterReciever { get; set; }
        public TypeofPlateLost? TypeofPlateLost { get; set; }


    }
}
