using Microsoft.AspNetCore.Http;
using System;

namespace DAV.Application.Dtos.GMS
{
    public class TrainingCenterFileAttachmentDto : AuditableDto
    {
        public int TrainingCenterFileAttachmentId { get; set; } = 0;
        public TcAttachmentDocumentType TcAttachmentDocumentTypes { get; set; }
        public required string FilePath { get; set; } = string.Empty;
        public required string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? ContentType { get; set; }
        public int TrainingCenterRegistrationId { get; set; }
		public required IFormFile File { get; set; }
		// Uncomment if needed:
		// public virtual required TrainingCenterRegistration TcRegistration { get; set; }
	}

    public enum TcAttachmentDocumentType
    {
        ManPowerDocument,
        AreaOfWorkDocument,
        MaterialDocument,
        OtherDocumentDocument
    }
}