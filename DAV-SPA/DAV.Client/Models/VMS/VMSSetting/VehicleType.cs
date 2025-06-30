
namespace DAV.Client.Models.VMS.VMSSetting
{
   public class VehicleType    {
        public int VehicleTypeId { get; set; }
        public required string Code { get; set; }    
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public int VehiclePlateCategoryId { get; set; }
        public string? BodyType { get; set; }
        public string? UnitPOfMeasurement { get; set; }
		public string? VerifiedService { get; set; }

	}
}
