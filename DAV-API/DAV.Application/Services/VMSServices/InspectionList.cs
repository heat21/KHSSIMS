using DAV.Domain.Models.VMS.VMSSetting;

namespace DAV.Application.Services.VMSServices
{
    internal class InspectionList : InspectionCheckList
    {
        public int VehicleInspectionId { get; set; }
        public int InspectionCheckListId { get; set; }
    }
}