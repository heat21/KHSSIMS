using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS
{
    public class VehicleTransferOutDto : AuditableDto
    {
        public int VehicleTransferOutId { get; set; }

        public DateTime? TransferedDate { get; set; }
        public string? TransferedReason { get; set; }

        public bool? IsTransfered { get; set; } = false;

        public int? CountryId { get; set; } = 0;
        public int? RegionId { get; set; } = 0;
        public int? ZoneId { get; set; } = 0;
        public int? WeredaId { get; set; } = 0;
		public int ExamPlaceId { get; set; }
        public int VehicleRegistrationId { get; set; }
	}
}