
namespace DAV.Client.Models.VMS.VMSSetting
{
    public class VehiclePlateCategory
    {
        public int VehiclePlateCategoryId { get; set; }
        public required string VehiclePlateCategoryCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }

    }
}
