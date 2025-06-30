using System.ComponentModel.DataAnnotations;

namespace Models.VMS
{
    public class LetterService
    {
        public int LetterServiceId { get; set; }
        public  TransferedTo TransferedTo { get; set; }
        public required string LetterRequester { get; set;}
        public required string LetterRequestNumber { get; set; }
        public DateTime LetterRequestDate { get; set; } = DateTime.Now;
        public required string LetterResponseNumber { get; set; }
        public DateTime LetterResponseDate { get; set; } = DateTime.Now;
        public required string LetterContent { get; set; }
        public string? LetterServiceNote { get; set; }

        //public required TransportAndRoadAuthority RedirectedTransportAndRoadAuthority { get; set; }
        public int LetterRequestingRegistrationId { get; set; }
        public required string ResponseLetterNumber {  get; set; }
        public DateTime TransferDate { get; set; } = DateTime.Now;
        public bool IsTransferApproved { get; set; }

        public int VehicleOwnershipCertificateId { get; set; }
        public int LetterTypeId { get; set; }
    }

    public enum TransferedTo
    {
        Region,
        Zone
    }
}
