using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class VehicleModel : Auditable

    {
        public int VehicleModelId { get; set; }
        public required string Model { get; set; }=string.Empty;
        public float Width { get; set; }
        public float  Length { get; set; }
        public float Height { get; set; }
        public float FrontBoardSize { get; set; }
        public int AxelLength { get; set; }
        public required string EngineCapacity { get; set; }
        public string? CylinderQuantity { get; set; }
        public required string HorsePower { get; set; }
        public required string FuelType { get; set; }
        public required string ManfacturerFactory { get; set; }
        public string? TyerFrontType { get; set; }
        public string? TyerRearType{ get; set; }
        public int TyerFrontQuantity { get; set; }
        public int TyerRearQuantity { get; set; }
        public int AxleFrontQuantity { get; set; }
        public int AxleRearQuantity { get; set; }
        public float Totalweight { get; set; }
        public float Unitweight { get; set; }
        public float LoadSize { get; set; }
        public float LoadAmount { get; set; } //people
        public required string DrivingType { get; set; }
        public required string MarshType { get; set; }

        //public virtual required ICollection<VehicleInspection> VehicleInspections { get; set; }
    }
}
