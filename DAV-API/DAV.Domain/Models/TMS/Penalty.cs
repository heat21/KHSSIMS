using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.TMS
{
    public class Penalty:Auditable
    {
        public int PenaltyId { get; set; }
        public required string LicenseNumber { get; set; }

        public required string Violation { get; set; }
        public decimal FineAmount { get; set; }
        public DateTime IssueDate { get; set; }
        public required string IssuedBy { get; set; }
        public string? Description { get; set; }

        public int? IncidentId { get; set; }
        public virtual Incident? Incident { get; set; }
    }
}

        

