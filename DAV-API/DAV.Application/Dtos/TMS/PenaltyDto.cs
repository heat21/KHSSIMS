using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.TMS
{
    public class PenaltyDto
	{ 

	public int PenaltyId { get; set; }
	public int? IncidentId { get; set; }
	public required string LicenseNumber { get; set; }

	public required string Violation { get; set; }
	public decimal FineAmount { get; set; }
	public DateTime IssueDate { get; set; }
	public required string IssuedBy { get; set; }
	public string? Description { get; set; }
}
}
        
