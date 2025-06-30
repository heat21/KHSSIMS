using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.TMS
{
    public class Incident : Auditable
    {
        public int IncidentId { get; set; }
        //   public int LicenseId { get; set; }
        public required string LicenseNumber { get; set; }
        public string? PlateNumber { get; set; }

        public required IncidentType IncidentType { get; set; }
        public required string   Location { get; set; }
        public required Severity Severity { get; set; }
        public DateTime IncidentDate { get; set; }
        public TimeOnly? IncidentTime { get; set; }      
        public required string Description { get; set; }
        public CauseOfIncident Cause { get; set; }
        public string? ImpactDamage { get; set; }
        public decimal? DamageAmount { get; set; }
        public required string ReportedBy { get; set; }
        public virtual List<IncidentDocument> IncidentDocuments { get; set; } = new List<IncidentDocument>();




    }
    public class IncidentDocument:Auditable
    {
        public int IncidentDocumentId { get; set; }
		public required string FilePath { get; set; } = string.Empty;
		public required string FileName { get; set; } = string.Empty;
		public long FileSize { get; set; }
		public string? ContentType { get; set; }
        public int IncidentId { get; set; }
       
     }

        public enum IncidentType
        {
            Accident,
            AbuseRule,

        }
    public enum Severity
    {
        Low,
        Miduim,
        Heigh,
        Critical
    }
    public enum CauseOfIncident
    {
        WetRoad,
        MechanicalFailure,
        DriverError,
        OtherCouses
    }
    }
