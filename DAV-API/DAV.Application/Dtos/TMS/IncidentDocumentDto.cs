using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.TMS
{
	public class IncidentDocumentDto
	{
		public int IncidentDocumentId { get; set; }
		public required string FilePath { get; set; } = string.Empty;
		public required string FileName { get; set; } = string.Empty;
		public long FileSize { get; set; }
		public string? ContentType { get; set; }
		public int IncidentId { get; set; }


	}




}
