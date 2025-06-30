namespace DAV.Client.Models.TMS
{
    public class WantedDriver
    {
        public int WantedDriverId { get; set; }
        public required string LicenseNumber { get; set; }

        public required WantedStatus WantedStatus { get; set; }
		public required WantedReason WantedReason { get; set; }
        public string? Description { get; set; }
    }

    public enum WantedStatus
    {
        NotWanted,
        Wanted,
        WarrantIssued,//A warrant has been issued for the arrest of the driver.
        Apprehended,//The driver or vehicle has been apprehended by the authorities.
        Missing,
        Escapee,
        Stolen,
        ArmedAndDangerous,


    }

    public enum WantedReason
	{
		NotWanted,
		TrafficViolations,
		CriminalActivity,
		Other
	}

}


