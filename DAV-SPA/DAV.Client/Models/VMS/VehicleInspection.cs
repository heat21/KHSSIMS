using DAV.Client.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Models.VMS
{
    public class VehicleInspection
    {
        public int VehicleInspectionId { get; set; }

        [StringLength(50, ErrorMessage = "Inspection Number can't be longer than 50 characters.")]
        public string? InspectionNumber { get; set; }

        [StringLength(100, ErrorMessage = "Verified Service can't be longer than 100 characters.")]
        public string? VerifiedService { get; set; }

        [Required(ErrorMessage = "Inspection Date is required.")]
        public DateTime InspectionDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Custom Duty Period is required.")]
        public DateTime CustomDutyPeriod { get; set; } = DateTime.Now;

        [StringLength(500, ErrorMessage = "Note can't be longer than 500 characters.")]
        public string? Note { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Front Board Size must be greater than or equal to zero.")]
        public float FrontBoardSize { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Back Board Size must be greater than or equal to zero.")]
        public float BackBoardSize { get; set; }

        [Required(ErrorMessage = "Vehicle Color is required.")]
        [StringLength(50, ErrorMessage = "Vehicle Color can't be longer than 50 characters.")]
        public string? VehicleColor { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Load Unit must be greater than or equal to zero.")]
        public float LoadUnit { get; set; }

        public int OrderNumber { get; set; }

        public string? VerifiedLoadSize { get; set; }

        public string? InspectionTableNumber { get; set; }

        [StringLength(50, ErrorMessage = "Custom Duty Worker Number can't be longer than 50 characters.")]
        public string? CustomDutyWorkerNumber { get; set; }

        [StringLength(50, ErrorMessage = "Inspection Machine Number can't be longer than 50 characters.")]
        public string? InspectionMachineNumber { get; set; }

        [StringLength(50, ErrorMessage = "Town Region Worker Number can't be longer than 50 characters.")]
        public string? TownRegionWorkerNumber { get; set; }

        public bool IsApproved { get; set; }

        [Required(ErrorMessage = "Vehicle Registration ID is required.")]
        public int VehicleRegistrationId { get; set; }

        [Required(ErrorMessage = "Vehicle Model ID is required.")]
        public int VehicleModelId { get; set; }

        [Required(ErrorMessage = "Inspection Checklist ID is required.")]
        public int InspectionCheckListId { get; set; }

        [Required(ErrorMessage = "Vehicle Inspection Reason ID is required.")]
        public int VehicleInspectionReasonId { get; set; }

        [Required(ErrorMessage = "Service Type ID is required.")]
        public int? ServiceTypeId { get; set; }

        public int InspectorRegistrationId { get; set; }

        [Required(ErrorMessage = "Country Made ID is required.")]
        public int? CountryMadeId { get; set; }

        public List<InspectionCheckList> InspectionCheckListItems { get; set; } = new List<InspectionCheckList>();

        public List<VehicleInspectionReason> VehicleInspectionReason { get; set; } = new List<VehicleInspectionReason>();
        public string? ServiceNumber { get; set; }
        [Required(ErrorMessage = "Vehicle Type  is required.")]
        public int? VehicleTypeId { get; set; }

        [Required(ErrorMessage = "Vehicle Plate Category  is required.")]
        public int? VehiclePlateCategoryId { get; set; }

        [Required(ErrorMessage = "Company Made is required.")]
        public int? CompanyMadeId { get; set; }

        [Required(ErrorMessage = "Major  is required.")]
        public int? MajorId { get; set; }

        public int? PlateNumberIssuanceId { get; set; }

        [Required(ErrorMessage = "Created Date is required.")]
        public DateTime CreatedDate { get; set; }

        [Required(ErrorMessage = "Chassis Number is required.")]
        [StringLength(50, ErrorMessage = "Chassis Number cannot exceed 50 characters.")]
        public string ChassisNumber { get; set; }

        [Required(ErrorMessage = "Engine Number is required.")]
        [StringLength(50, ErrorMessage = "Engine Number cannot exceed 50 characters.")]
        public string EngineNumber { get; set; }

        public string? InspectorName { get; set; }

        [StringLength(100, ErrorMessage = "Model cannot exceed 100 characters.")]
        public string? Model { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Width must be greater than or equal to 0")]
        public float? Width { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Length must be greater than or equal to 0")]
        public float? Length { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Height must be greater than or equal to 0")]
        public float? Height { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Axel length must be greater than or equal to zero.")]
        public int? AxelLength { get; set; }

        public string EngineCapacity { get; set; }
        public string? CylinderQuantity { get; set; }
        public string? HorsePower { get; set; }
        public string? FuelType { get; set; }
        public string? ManfacturerFactory { get; set; }
        public string? TyerFrontType { get; set; }
        public string? TyerRearType { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Tyer Front Quantity must be greater than or equal to zero.")]
        public int? TyerFrontQuantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Tyer Rear Quantity must be greater than or equal to zero.")]
        public int? TyerRearQuantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Axle Front Quantity must be greater than or equal to zero.")]
        public int? AxleFrontQuantity { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Axle Rear Quantity must be greater than or equal to zero.")]
        public int? AxleRearQuantity { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Total weight must be greater than or equal to 0")]
        public float? Totalweight { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Unit weight must be greater than or equal to 0")]
        public float? Unitweight { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Load Size must be greater than or equal to 0")]
        public float? LoadSize { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Load Amount must be greater than or equal to 0")]
        public float? LoadAmount { get; set; }
        public int? LetterHeaderId { get; set; } = 1;

        public string? DrivingType { get; set; }
        public string? MarshType { get; set; }
        public string? CheckedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? CheckedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? CreatedByFullName { get; set; } = string.Empty;
        public string? CheckedByFullName { get; set; } = string.Empty;

        public string? ApprovedFullName { get; set; } = string.Empty;

        public bool IsChecked { get; set; }

        public bool IsVoid { get; set; }
        public bool IsPrintApproved { get; set; }
        public string? VoidBy { get; set; }
        public DateTime? VoidDate { get; set; }

        public int? OwnerId { get; set; }

        public bool? IsPassed { get; set; }

        public bool? IsItHAsProblem { get; set; }

        [Required(ErrorMessage = "Manufacturer Year is required.")]
        [StringLength(4, ErrorMessage = "Manufacturer Year must be a 4-digit year.")]
        public string ManufacturerYear { get; set; }

        [Required(ErrorMessage = "Chassis Manufacturer  is required.")]
        public int? ChassisManufacturerId { get; set; }

        [Required(ErrorMessage = "Body Manufacturer  is required.")]
        public int? BodyManufacturerId { get; set; }

        [Required(ErrorMessage = "Plate Size  is required.")]
        public int? PlateSizeId { get; set; }

        [Required(ErrorMessage = "Body Type  is required.")]
        public int? BodyTypeId { get; set; }

        [Required(ErrorMessage = "Unit Measurement  is required.")]
        public int? UnitMeasurementId { get; set; }

        [Required(ErrorMessage = "Verified Service  is required.")]
        public int? VerifiedServiceId { get; set; }

        public bool IsChangeInspection { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsEditAfterCertificatePrint { get; set; } = true;
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }


    }
}
