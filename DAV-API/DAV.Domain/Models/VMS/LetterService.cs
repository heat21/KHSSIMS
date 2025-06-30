using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS
{
    public class LetterService:Auditable
    {
        public int LetterServiceId { get; set; }
        public required string LetterRequester { get; set;}
        public required string LetterRequestNumber { get; set; }
        public DateTime LetterRequestDate { get; set; }
        public required string LetterResponseNumber { get; set; }
        public DateTime LetterResponseDate { get; set; }
        public required string LetterContent { get; set; }
        public string? LetterServiceNote { get; set; } 
        public required string ResponseLetterNumber {  get; set; }
        public DateTime TransferDate { get; set; }
        public bool IsTransferApproved { get; set; }

        public int VehicleOwnershipCertificateId { get; set; }
        public virtual required VehicleOwnershipCertificate VehicleOwnershipCertificate { get; set; }
        public int LetterTemplatesId { get; set; }  
        public virtual LetterTemplates LetterTemplates { get; set; }
    }

    public enum TransferedTo
    {
        Region,
        Zone
    }
}
