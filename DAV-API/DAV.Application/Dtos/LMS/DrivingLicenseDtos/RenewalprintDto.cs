using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class RenewalprintDto
    {
        public int LicenseRenewalId { get; set; }
        public int LicenseId { get; set; }
        public  required int LicenseNumber { get; set; }
        public  required string FulNameLocal { get; set; }
        public  required string FullNameEnglish { get; set; }
        public string? Region { get; set; }
        public string ?Zone { get; set; }
        public string ?Wereda{ get; set; }
        public string ?Kebele { get; set; }
        public string ? Nationality{ get; set; }
        public Gender Gender { get; set; }
    
        public string ?ExpirationDate { get; set; }
        public string ?LicenseType { get; set; }
        public string ?LicenseLevel { get; set; }
        public string ?Photo { get; set; }
        public string ? PhoneNumber { get; set; }
   
        public int RenewalDay { get; set; }
        public int RenewalMonth { get; set; }
        public int RenewalYear { get; set; }
        public int IssueMonth { get; set; }
        public int IssueDay { get; set; }
        public int IssueYear { get; set; }
        public int ExpirationDay { get; set; }
        public int  ExpirationMonth { get; set; }
        public int  ExpirationYear { get; set; }
        public int BirthDay { get; set; }
        public int BirthMonth { get; set; }
        public int BirthYear { get; set; }



    }
}
