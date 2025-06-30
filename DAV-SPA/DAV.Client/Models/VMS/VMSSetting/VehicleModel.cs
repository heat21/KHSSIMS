using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.VMS.VMSSetting
{
    public class VehicleModel
    {
        public int VehicleModelId { get; set; }
      
        [Required(ErrorMessage = "Model is required")]
        public string Model { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Width must be greater than or equal to 0")]
        public float Width { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Length must be greater than or equal to 0")]
        public float Length { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Height must be greater than or equal to 0")]
        public float Height { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Front Board Size must be greater than or equal to 0")]
        public float FrontBoardSize { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Axel length must be greater than or equal to zero.")]
        public int AxelLength { get; set; }

        public string EngineCapacity { get; set; }

        public string? CylinderQuantity { get; set; }

        [Required(ErrorMessage = "Horse Power is required")]
        public string HorsePower { get; set; }

        [Required(ErrorMessage = "Fuel Type is required")]
        public string FuelType { get; set; }

        [Required(ErrorMessage = "Manufacturer Factory is required")]
        public string ManfacturerFactory { get; set; }

        public string? TyerFrontType { get; set; }
        public string? TyerRearType { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Axel length must be greater than or equal to zero.")]

        public int TyerFrontQuantity { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Axel length must be greater than or equal to zero.")]

        public int TyerRearQuantity { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Axel length must be greater than or equal to zero.")]

        public int AxleFrontQuantity { get; set; }
        [Range(0, int.MaxValue, ErrorMessage = "Axel length must be greater than or equal to zero.")]

        public int AxleRearQuantity { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Total weight must be greater than or equal to 0")]
        public float Totalweight { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Unit weight must be greater than or equal to 0")]
        public float Unitweight { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Load Size must be greater than or equal to 0")]
        public float LoadSize { get; set; }

        [Range(0, float.MaxValue, ErrorMessage = "Load Amount must be greater than or equal to 0")]
        public float LoadAmount { get; set; }

        [Required(ErrorMessage = "Driving Type is required")]
        public string DrivingType { get; set; }

        [Required(ErrorMessage = "Marsh Type is required")]
        public string MarshType { get; set; }
    }
}
