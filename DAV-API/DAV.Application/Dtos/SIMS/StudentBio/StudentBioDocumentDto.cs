using DAV.Domain.Models.SIMS.StudentBio;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.SIMS.StudentBio
{
    public class StudentBioDocumentDto
    {
        public int StudentBioDocumentId { get; set; }
        public StudentBioDocumentType StudentBioDocumentTypes { get; set; }
        public required string FilePath { get; set; } = string.Empty;
        public required string FileName { get; set; } = string.Empty;
        public required string CreatedBy { get; set; } = string.Empty;
        public long FileSize { get; set; } = 0;
        public string? ContentType { get; set; } = string.Empty;
        public int StudentBioId { get; set; }
        public IFormFile File { get; set; }
    }
}
