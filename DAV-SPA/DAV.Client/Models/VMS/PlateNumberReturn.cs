using System.ComponentModel.DataAnnotations;

namespace Models.VMS
{
     public class PlateNumberReturn
    {
        public int PlateNumberReturnId { get; set; }
        public DateTime ActualPlateNumberReturnDate { get; set; } = DateTime.Now;// If the Actual return date
                                                           // is passed penalty payment
        public int PlateNumberIssuanceId { get; set; }
		public int VehicleRegistrationId { get; set; }
		public int VehiclePlateCategoryId { get; set; }

	}
}
