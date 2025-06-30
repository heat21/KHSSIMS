using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.VMS
{
    public class FileAttachment
    {

    
        public int FileAttachmentId { get; set; }
        public AttachmentDocumentType AttachmentDocumentTypes { get; set; }
        public required string FilePath { get; set; } = string.Empty;
        public required string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; } = long.MaxValue;
        public string? ContentType { get; set; }


        public int VehicleRegistrationId { get; set; }
    }
    public enum AttachmentDocumentType
    {
        DeclarationDocument,
        InvoiceDocument,
        AuctionDocument
    }
}
