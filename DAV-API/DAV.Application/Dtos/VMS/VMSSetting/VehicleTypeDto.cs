using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class VehicleTypeDto
    {
        public int VehicleTypeId { get; set; }
        public required string Code { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
		public string? BodyType { get; set; }
		public string? UnitPOfMeasurement { get; set; }

		public int VehiclePlateCategoryId { get; set; }
		public string? VerifiedService { get; set; }

	}
}
