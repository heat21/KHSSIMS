using DAV.Application.Dtos.Auth;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.GMSSetting;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.VMS;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAV.Application.Dtos.GMS
{
    public class GarageFileAttachmentDto
    {
        public int GarageFileAttachmentId { get; set; } = 0;
        public AttachmentDocumentType AttachmentDocumentTypes { get; set; }
        public required string FilePath { get; set; } = string.Empty;
        public required string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? ContentType { get; set; }


        public int InspectionInstitutionRegistrationId { get; set; }
        public required IFormFile File { get; set; }

    }



    public enum AttachmentDocumentType
{
    ManPowerDocument=0,
    AreaOfWorkDocument=1,
    MaterialDocument=2,
    OtherDocumentDocument=3,
}
}