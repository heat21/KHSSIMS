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
	public class AnnualInspectionPrintDto:AuditableDto
	{
		
		public string? FullPlateNumber { get; set; }
		public string? VehicleType { get; set; }
		public string? VehicelCatagory { get; set; }
		public string? EngineNumber { get; set; }
		public string? ChassisNumber { get; set; }
		public int? VehicleRegistrationId { get; set; }
		public int? AnnualVehicleInspectionId { get; set; }
		public float? LoadSize { get; set; }
		public float? LoadAmount { get; set; }
		public string? VehicleModel { get; set; }
		public string? UnitMeasurement { get; set; }
		public DateTime? InspectionDate { get; set; }
        public string? LicenseHeaderPhotoUrl { get; set; }

    }
}



