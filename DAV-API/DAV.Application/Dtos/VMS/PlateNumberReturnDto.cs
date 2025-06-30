using DAV.Application.Dtos.VMS.VMSSetting;

namespace DAV.Application.Dtos.VMS
{
   public class PlateNumberReturnDto
    {
		public int PlateNumberReturnId { get; set; }
		public DateTime ActualPlateNumberReturnDate { get; set; }// If the Actual return date
																 // is passed penalty payment
		public int PlateNumberIssuanceId { get; set; }
		public VehiclePlateCategoryDto VehiclePlateCategory { get; set; }
	}
}
