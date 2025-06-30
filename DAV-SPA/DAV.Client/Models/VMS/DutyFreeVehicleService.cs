using System.ComponentModel.DataAnnotations;

namespace Models.VMS
{
    public class DutyFreeVehicleService
    {
        public int DutyFreeVehicleServiceId { get; set; }
        public  DutyType DutyType { get; set; }

        public required string ServiceNumber { get; set; }
        public required string DutyFreeAllowanceLetterNumber { get; set; } 
        public DateTime DutyFreeIssueDate { get; set; }
        public required string DutyFreeReason { get; set; }
        public string? DutyFreeIssueNote {  get; set; }
        public bool IsDutyFreeApproved { get; set; }    
        public required string DutyFreeReleaseLetterNumber { get; set; }
        public DateTime DutyFreeReleaseDate { get; set; }   
        public string? DutyFreeReleaseReason { get; set; }
        public string? DutyFreeReleaseNote { get; set; } 
        public bool IsDutyFreeReleased { get; set; }    
        public int VehicleOwnershipCertificateId { get; set; }
    }
    public enum DutyType
    {
        DutyFree, 
        DutyFreeRelease
    }
}
