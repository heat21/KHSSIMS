using  DAV.Domain.Models.VMS;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.VMS.VehicleRegistration;

namespace DAV.Application.Dtos.VMS
{
    public class FileAttachmentDto
    {
        
        public  int FileAttachmentId { get; set; }
        public AttachmentDocumentType AttachmentDocumentTypes { get; set; }
        public required string FilePath { get; set; } = string.Empty;
        public required string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? ContentType { get; set; }
        public int VehicleRegistrationId { get; set; } = 0;
    public int? OwnerId { get; set; }
        public int? InspectorTechnicianRegistrationId { get; set; }
        public int? InspectionInstitutionRegistrationId { get; set; }
        public required IFormFile File { get; set; }


    }
    public enum AttachmentDocumentType
    {
        DeclarationDocument =0,
        InvoiceDocument =1,
        AuctionDocument =2,
        TransferDocument =3,
    } 
}
