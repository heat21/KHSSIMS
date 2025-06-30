using DAV.Domain.Common;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS
{
    public class VehicleInspection:Auditable
    {

        public int VehicleInspectionId { get; set; }
        //public required string InspectionInstitution { get; set; }
        public string? InspectionNumber { get; set; }
        public string? VerifiedService { get; set; }
        public DateTime InspectionDate { get; set; }
        public DateTime CustomDutyPeriod { get; set; }
        public string? Note { get; set; }
        public float FrontBoardSize { get; set; }
        public float BackBoardSize { get; set; }
        public string? VehicleColor { get; set; }
        public float LoadUnit { get; set; }
        
        public int OrderNumber { get; set; }
        public string? VerifiedLoadSize { get; set; }
        public string? InspectionTableNumber { get; set; }
        public string? CustomDutyWorkerNumber { get; set; }
        public string? InspectionMachineNumber { get; set; }
        public string? TownRegionWorkerNumber { get; set; }
        public bool IsApproved { get; set; }

        ////relationship
        public int? CompanyMadeId { get; set; }
        public virtual CompanyMade? CompanyMade { get; set; }
        public int? CountryMadeId { get; set; }
        public virtual CountryMade? CountryMade { get; set; }
        public int? OwnerId { get; set; }
        //public bool? IsPassed { get; set; }
        //public bool? IsItHAsProblem { get; set; }

        public int? VehicleModelId { get; set; }
        public virtual VehicleModel? VehicleModel { get; set; }
        public int? MajorId { get; set; }
        public virtual Major? Major { get; set; }
       
        public int VehicleRegistrationId { get; set; }
		public virtual required VehicleRegistration VehicleRegistration {  get; set; } 
        public int? VehicleTypeId { get; set; }
        public virtual VehicleType? VehicleType { get; set; }
        public int ServiceTypeId { get; set; }
        public virtual  ServiceType ServiceType { get; set; }
        public int? VehiclePlateCategoryId { get; set; }

        public int InspectionCheckListId { get; set; }
        public virtual required ICollection<InspectionCheckList> InspectionCheckLists { get; set; }
        public int VehicleInspectionReasonId { get; set; }
        public virtual ICollection <VehicleInspectionReason> VehicleInspectionReasons  { get; set; }
        public int? InspectorRegistrationId { get; set; }
       // public virtual ICollection<InspectorRegistration> InspectorRegistrations { get; set; }
        public  string ChassisNumber { get; set; }
        public string? EngineNumber { get; set; }
        public string? InspectorName { get; set; }
        public int? LetterHeaderId { get; set; }

        public string? Model { get; set; } 
        public float? Width { get; set; }
        public float? Length { get; set; }
        public float? Height { get; set; }
       
        public int ? AxelLength { get; set; }
        public string? EngineCapacity { get; set; }
        public string? CylinderQuantity { get; set; }
        public string? HorsePower { get; set; }
        public string? FuelType { get; set; }
        public string? ManfacturerFactory { get; set; }
        public string? TyerFrontType { get; set; }
        public string? TyerRearType { get; set; }
        public int? TyerFrontQuantity { get; set; }
        public int? TyerRearQuantity { get; set; }
        public int? AxleFrontQuantity { get; set; }
        public int? AxleRearQuantity { get; set; }
        public float? Totalweight { get; set; }
        public float? Unitweight { get; set; }
        public float? LoadSize { get; set; }
        public float? LoadAmount { get; set; } //people
        public  string? DrivingType { get; set; }
        public string? MarshType { get; set; }
        public string? ServiceNumber { get; set; }
        public string? CheckedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? CheckedDate { get; set; }
        public DateTime? ApprovedDAte { get; set; }
        public bool IsChecked { get; set; }

        public bool IsVoid { get; set; }
		public string? VoidBy { get; set; }
		public DateTime? VoidDate { get; set; }

		public string? ManufacturerYear { get; set; }
        public int ChassisManufacturerId { get; set; }
        public int BodyManufacturerId { get; set; }
        public int PlateSizeId { get; set; }
        public int BodyTypeId { get; set; }
        public int? UnitMeasurementId { get; set; }

		public int? VerifiedServiceId { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPrintApproved { get; set; }
        public bool IsEditAfterCertificatePrint { get; set; } = true;



    }
}
