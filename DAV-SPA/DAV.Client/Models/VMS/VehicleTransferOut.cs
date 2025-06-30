using DAV.Client.Models.VMS.VMSSetting;
using DAV.Client.Models.VMS;
using System.ComponentModel.DataAnnotations;
using System;
using System.Text.Json.Serialization;
namespace Models.VMS
{
    public class VehicleTransferOut 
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