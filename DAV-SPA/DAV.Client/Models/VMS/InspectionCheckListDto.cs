using System.ComponentModel.DataAnnotations;
using Models.Settings;
using DAV.Client.Models.Settings;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Diagnostics.Metrics;
using System.Reflection;


namespace Models.VMS
{
    public class InspectionCheckListDto
    {
        public int InspectionCheckListId { get; set; }
        public decimal RollNumber { get; set; }
        public required string InspectionList { get; set; }
        public string? InspectionResultDescription { get; set; }
        public bool IsChecked { get; set; }
        // public int VehicleInspectionId { get; set; }
        //public virtual required VehicleInspection VehicleInspection { get; set; }

    }
}
