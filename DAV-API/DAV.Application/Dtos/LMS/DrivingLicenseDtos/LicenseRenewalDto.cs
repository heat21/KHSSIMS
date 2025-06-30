using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class LicenseRenewalDto:AuditableDto
    {
        public int LicenseRenewalId { get; set; }
        public int RenewalDay { get; set; }
        public int RenewalMonth { get; set; }
        public int RenewalYear { get; set; }
        public int? RenewalFromDay { get; set; }
        public int? RenewalFromMonth { get; set; }
        public int? RenewalFromYear { get; set; }
        public int? RenewalUpToDay { get; set; }
        public int? RenewalUpToMonth { get; set; }
        public int? RenewalUpToYear { get; set; }
        public RenewalReason Reason { get; set; }
        public string? LetterNumber { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? CardSerialNumber { get; set; }
        public string? Remark { get; set; }
        public int? LetterDay { get; set; }
        public int? LetterMonth { get; set; }
        public int? LetterYear { get; set; }
        public int CountryId { get; set; }
        public int LicenseId { get; set; }
        public string? ForiegnLicenseNumber { get; set; }
        public string? PoliceLetterNumber { get; set; }
        public int? PoliceLetterDay { get; set; }
        public int? PoliceLetterMonth { get; set; }
        public int? PoliceLetterYear { get; set; }
        public int? PaymentOrderId { get; set; }
        public bool IsRenewalApproved { get; set; }
        public string? InsertedBy { get; set; }
        public int? LicenseTypeId { get; set; }


    }
	//public enum RenewalReason
	//{
	//	Other,
	//	Expired,
	//	Lost,
	//}
}
