using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.DrivingLicense
{

	public class LicenseDocumentAttachment : Auditable // file attachment 
	{
		public int LicenseDocumentAttachmentId { get; set; }
		public LicenseDocumentTypes LicenseDocumentTypes { get; set; }
		public required string FilePath { get; set; } = string.Empty;
		public required string FileName { get; set; } = string.Empty;
		public long FileSize { get; set; } = 0;
		public string? ContentType { get; set; } = string.Empty;
		public int LicenseId { get; set; }

	}
	public enum LicenseDocumentTypes
	{
		Id,
		EducationalDocuments,
		OtherDocuments,
	}

}
