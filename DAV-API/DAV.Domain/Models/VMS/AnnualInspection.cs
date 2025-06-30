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
    public class AnnualInspection : Auditable
    {

        public int AnnualInspectionId { get; set; }
        //public required string InspectionInstitution { get; set; }
        public DateTime? InspectionDate { get; set; }
        public DateTime? PreviousInspectionDate { get; set; }

        //public float? LoadUnit { get; set; }
        //public required string TechnicianName { get; set; }
        //public required string GarageInstitutionName { get; set; }

        //public int OrderNumber { get; set; }
        //public string? VerifiedLoadSize { get; set; }
        public required string InspectionTableNumber { get; set; }=string.Empty;
       //public string? CustomDutyWorkerNumber { get; set; }
       // public string? InspectionMachineNumber { get; set; }
       // public string? TownRegionWorkerNumber { get; set; }
        public bool? IsActive { get; set; }
		public int? LetterHeaderId { get; set; }

		////relationship
		public int? MajorId { get; set; }
        //public virtual Major? Major { get; set; }
        public int? PlateNumberIssuanceId { get; set; }
       // public virtual PlateNumberIssuance? PlateNumberIssuances { get; set; }
        public int VehicleRegistrationId { get; set; }
		//public virtual required VehicleRegistration VehicleRegistration {  get; set; } 
        public int? VehicleTypeId { get; set; }
        //public virtual VehicleType? VehicleType { get; set; }
        public int ServiceTypeId { get; set; }
        //public virtual  ServiceType ServiceType { get; set; }
        public int? VehiclePlateCategoryId { get; set; }
		public int InspectionTechnicianId { get; set; }
		public int InspectionInstitutionId { get; set; }


        public int VehicleInspectionId { get; set; }
        public int? AnnualInspectioDay { get; set; }
        public int? AnnualInspectioMonth { get; set; }
        public int? AnnualInspectioYear { get; set; }
        public int? PerviousInspectioDay { get; set; }
        public int? PerviousInspectioMonth { get; set; }
        public int? PerviousInspectioYear { get; set; }
    }
}
