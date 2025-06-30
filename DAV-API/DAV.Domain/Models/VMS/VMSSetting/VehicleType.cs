using DAV.Domain.Common;
namespace DAV.Domain.Models.VMS.VMSSetting
{
   public class VehicleType:Auditable
    {
        public int VehicleTypeId { get; set; }
        public required string Code { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public string? BodyType { get; set; }
        public string? UnitPOfMeasurement { get; set; }

        public int VehiclePlateCategoryId { get; set; }
        public virtual VehiclePlateCategory VehiclePlateCategory { get; set; }
		public string? VerifiedService { get; set; }


	}
}
