using DAV.Client.Models.Common;
using System.ComponentModel.DataAnnotations;



    public class GarageFileAttachment
    {
        public int GarageFileAttachmentId { get; set; } = 0;
        public AttachmentDocumentType AttachmentDocumentTypes { get; set; }
        public required string FilePath { get; set; } = string.Empty;
        public required string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string? ContentType { get; set; }


        public int InspectionInstitutionRegistrationId { get; set; }
    }



    public enum AttachmentDocumentType
    {
        ManPowerDocument,
        AreaOfWorkDocument,
        MaterialDocument,
        OtherDocumentDocument
    }



