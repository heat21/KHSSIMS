using DAV.Domain.Common;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class PlateSize : Auditable
    {
        public int PlateSizeId { get; set; }
        public decimal PlateWidth { get; set; }
        public decimal PlateHeight { get; set;}
        public string? PlateDescription { get; set; }
    }
}
