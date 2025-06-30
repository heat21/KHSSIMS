namespace DAV.Client.Models.TMS
{
    public class Penalty
    {
        public int PenaltyId { get; set; }
        public int? IncidentId { get; set; }
        //public Incident? Incident { get; set; }
        public required string LicenseNumber { get; set; }

        public required string Violation { get; set; }
        public decimal FineAmount { get; set; }
        public DateTime IssueDate { get; set; }
        public required string IssuedBy { get; set; }
        public string? Description { get; set; }
    }
}
