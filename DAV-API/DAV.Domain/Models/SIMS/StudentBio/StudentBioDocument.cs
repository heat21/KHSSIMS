using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.SIMS.StudentBio
{
  
        public class StudentBioDocument : Auditable // file attachment 
        {
            public int StudentBioDocumentId { get; set; }
            public StudentBioDocumentType StudentBioDocumentTypes { get; set; }
            public required string FilePath { get; set; } = string.Empty;
            public required string FileName { get; set; } = string.Empty;
            public long FileSize { get; set; } = 0;
            public string? ContentType { get; set; } = string.Empty;
            public int StudentBioId { get; set; }

        }
        public enum StudentBioDocumentType
    {
            Id,
            EducationalDocuments,
            GradeEightCertificate,
            RecorededTranscript,
            GaurdianDocuments,
            OtherDocuments,
        }
 

}

