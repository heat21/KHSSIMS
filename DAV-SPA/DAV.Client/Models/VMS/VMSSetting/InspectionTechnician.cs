using DAV.Client.Models.Settings;

namespace DAV.Client.Models.VMS.VMSSetting
{
    public class InspectionTechnician
    {
        public int InspectionTechnicianId { get; set; }
        public required string FullName { get; set; }
        public required string FullNameLocal { get; set; }
        public Gender Gender { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Address { get; set; }
        public int InspectionInstitutionId { get; set; }
        //public virtual required InspectionInstitution InspectionInstitution { get; set; }
    }
}
