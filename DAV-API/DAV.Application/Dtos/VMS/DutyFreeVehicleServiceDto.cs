using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS
{
    public class DutyFreeVehicleServiceDto
    {
        public int DutyFreeVehicleServiceId { get; set; }
        public DutyType DutyType { get; set; }
        public string? ServiceNumber { get; set; }
        public string? DutyFreeAllowanceLetterNumber { get; set; }
        public DateTime DutyFreeIssueDate { get; set; }
        public string? DutyFreeReason { get; set; }
        public string? DutyFreeIssueNote { get; set; }
        public bool IsDutyFreeApproved { get; set; }
        public string? DutyFreeReleaseLetterNumber { get; set; }
        public DateTime DutyFreeReleaseDate { get; set; }
        public string? DutyFreeReleaseReason { get; set; }
        public string? DutyFreeReleaseNote { get; set; }
        public bool IsDutyFreeReleased { get; set; }
        //public int VehicleOwnershipCertificateId { get; set; }
    }
}