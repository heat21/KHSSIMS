using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.LMS.ApplicantRegistration.Applicant;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class TransferLicenseDto
    {
        public int ApplicantId { get; set; }
        public int LicenseId { get; set; }
        public string? FullNameLocal { get; set; }
        public string? PhoneNumber { get; set; }
        public BloodType Blood { get; set; }
        public Gender Gender { get; set; }
        public string? FullNameEnglish { get; set; }
        public string? LicenseNumber { get; set; }
        public string? ProfileImage { get; set; }
        public string? LicenseType { get; set; }
        public string? LicenseLevel { get; set; }
        public int? BirthDay { get; set; }
        public int ?BirthMonth { get; set; }
        public int ?BirthYear { get; set; }
        public int? Year { get; set; }
        public int ?Month { get; set; }
        public int ?Date { get; set; }

        public DateTime IssueDate  { get; set; }
        public DateTime ExpirDate  { get; set; }
        public int IssueDay { get; set; }
        public int IssueMonth { get; set; }
        public int IssueYear { get; set; }
        public int ExpirationDay { get; set; }
        public int ExpirationMonth { get; set; }
        public int ExpirationYear { get; set; }
        public string? Nationality { get; set; }
        public string? Region { get; set; }
        public string? LicenseTypes { get; set; }
        public string? Zone { get; set; }
        public string? Wereda { get; set; }
        public string? Kebele { get; set; }
        public string? HouseNumber { get; set; }
        public  string? LicenseFirstName { get; set; }
        public  string? LicenseFirstNameEnglish { get; set; }
        public  string? LicenseMiddleName { get; set; }
        public string ?LicenseMiddleNameEnglish { get; set; }
        public  string ?LicenseLastName { get; set; }
        public  string ?LicensePhoneNumber { get; set; }
        public string ?LicenseEmail { get; set; }
        public string ? OrginalLicenseType { get; set; }
       // public string ? SecondaryLice { get; set; }
        public string ?LicenseLastNameEnglish { get; set; }
        public DateTime LicenseBirthDate { get; set; }
    }
}
