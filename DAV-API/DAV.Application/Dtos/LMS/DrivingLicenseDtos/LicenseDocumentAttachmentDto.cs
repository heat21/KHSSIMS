using DAV.Domain.Common;
using DAV.Domain.Models.LMS.DrivingLicense;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
	public class LicenseDocumentAttachmentDto: AuditableDto
	{
	
			public int LicenseDocumentAttachmentId { get; set; }
			public LicenseDocumentTypes LicenseDocumentTypes { get; set; }
			public required string FilePath { get; set; } = string.Empty;
			public required string FileName { get; set; } = string.Empty;
			public long FileSize { get; set; } = 0;
			public string? ContentType { get; set; } = string.Empty;
			public int LicenseId { get; set; }
		     public IFormFile File { get; set; }

	}
	}

