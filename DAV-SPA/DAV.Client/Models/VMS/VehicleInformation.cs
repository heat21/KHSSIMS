using DAV.Client.Models.Settings;

namespace Models.VMS
{
    public class VehicleInformation
    {
        public int VehicleRegistrationId { get; set; }
        public string? ChassisNumber { get; set; }
        public string? PlateNumber { get; set; }
        public string? FirstName { get; set; }
        public VehicleRegistration VehicleRegistration { get; set; } = default!;
        public PlateNumberIssuance CurrentPlate { get; set; } = default!;
        public Owner CurrentOwner { get; set; } = default!;
        public VehicleInspection CurrentInspection { get; set; } = default!;
        public VehicleInjunction CurrentInjunction { get; set; } = default!;
        public AnnualInspection CurrentAnnualInspection { get; set; } = default!;

        public List<Owner> PreviousOwners { get; set; } = new List<Owner>();
        public List<VehicleRegistration> Vehicles { get; set; } = new List<VehicleRegistration>();

        public List<VehicleInspection> PreviousInspections { get; set; } = new List<VehicleInspection>();
        public List<PlateNumberIssuance> PreviousPlates { get; set; } = new List<PlateNumberIssuance>();
        public List<VehicleInjunction> PreviousInjunctions { get; set; } = new List<VehicleInjunction>();
        public List<AnnualInspection> PreviousAnnualInspections { get; set; } = new List<AnnualInspection>();
        public List<PlateNumberIssuance>? CurrentPlates { get; set; } = new List<PlateNumberIssuance>();
        public List<VehicleInspection>? CurrentInspections { get; set; } = new List<VehicleInspection>();
        public List<VehicleTransferOut> TansferHistory { get; set; } = new List<VehicleTransferOut>();



    }

    public class PlateDetails
{
    public string? FullPlateNumber { get; set; }
}
}