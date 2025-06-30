
using DAV.Domain.Models.TMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.TMS

{
    public class IncidentDto
    {
        public int IncidentId { get; set; }
        //   public int LicenseId { get; set; }
        public required string LicenseNumber { get; set; }
        public string? PlateNumber { get; set; }

        public required IncidentType IncidentType { get; set; }
        public required string Location { get; set; }
        public required Severity Severity { get; set; }
        public DateTime IncidentDate { get; set; }
        public TimeOnly? IncidentTime { get; set; }
        public required string Description { get; set; }
        public CauseOfIncident Cause { get; set; }
        public string? ImpactDamage { get; set; }
        public decimal? DamageAmount { get; set; }
        public required string ReportedBy { get; set; }

    }
}
