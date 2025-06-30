using DAV.Domain.Common;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ApplicantRegistrationDtos
{
	public class ApplicantDocumentDto:AuditableDto

    {
        public int ApplicantDocumentId { get; set; }
        public ApplicantDocumentType ApplicantDocumentTypes { get; set; }
        public required string FilePath { get; set; } = string.Empty;
        public required string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; } = 0;
        public string? ContentType { get; set; } = string.Empty;
        public int ApplicantId { get; set; }
        public IFormFile File { get; set; }
    }
    public enum ApplicantDocumentType
    {
        Id,
        EducationalDocuments,
        OtherDocuments,
    }
}
