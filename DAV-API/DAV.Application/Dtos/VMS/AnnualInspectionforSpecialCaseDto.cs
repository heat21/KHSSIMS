using DAV.Application.Dtos;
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

namespace DAV.Application.Dtos.VMS
{
    public class AnnualInspectionforSpecialCaseDto : AuditableDto
    {

        public int AnnualInspectionSpecialCaseVehicleId { get; set; }
        public DateTime? InspectionDate { get; set; }
        public DateTime? PreviousInspectionDate { get; set; }
        public bool? IsActive { get; set; }
		public int? LetterHeaderId { get; set; }
        public string? PlateNumber { get; set; }
        public int? VehicleTypeId { get; set; }
        public int? ServiceTypeId { get; set; }
        public int? UnitOfMesearmentId { get; set; }
        public int? VehiclePlateCategoryId { get; set; }
		public int InspectionTechnicianId { get; set; }
		public int InspectionInstitutionId { get; set; }
		public int? VehicleModelId { get; set; }
        public int? AnnualInspectioDay { get; set; }
        public int? AnnualInspectioMonth { get; set; }
        public int? AnnualInspectioYear { get; set; }
        public int? PerviousInspectioDay { get; set; }
        public int? PerviousInspectioMonth { get; set; }
        public int? PerviousInspectioYear { get; set; }
        public string? ChasisNumber { get; set; }
        public string? EngineNumber { get; set; }
    }
}
