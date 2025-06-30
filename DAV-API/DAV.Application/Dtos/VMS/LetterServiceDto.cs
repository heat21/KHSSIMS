using System;
using DAV.Domain.Models.VMS;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS
{
    public class LetterServiceDto
    {
        public int LetterServiceId { get; set; }
        public string? LetterRequester { get; set; }
        public string? LetterRequestNumber { get; set; }
        public DateTime LetterRequestDate { get; set; }
        public string? LetterResponseNumber { get; set; }
        public DateTime LetterResponseDate { get; set; }
        public string? LetterContent { get; set; }
        public string? LetterServiceNote { get; set; }
        public string? ResponseLetterNumber { get; set; }
        public TransferedTo TransferedTo { get; set; }
        public DateTime TransferDate { get; set; }
        public bool IsTransferApproved { get; set; }
       // public int VehicleOwnershipCertificateId { get; set; }
    }
}
