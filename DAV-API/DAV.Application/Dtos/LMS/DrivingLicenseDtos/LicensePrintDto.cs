using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
	public class LicensePrintDto
	{
		public int LicenseId { get; set; }
		public RegistrationType RegistrationType { get; set; }
		public string? FullNameLocal { get; set; }
		public string? FullNameEnglish { get; set; }
		public string? FirstName { get; set; }
		public string? FirstNameEnglish { get; set; }
		public string? MiddleName { get; set; }
		public string? MiddleNameEnglish { get; set; }
		public string? LastName { get; set; }
		public string? PhoneNumber { get; set; }
		public string? Email { get; set; }
		public string? LastNameEnglish { get; set; }
		public DateTime? BirthDate { get; set; }
		public int BirthDay { get; set; }
		public int BirthMonth { get; set; }
		public int BirthYear { get; set; }
		public string? Photo { get; set; }
		public string? ApplicantPhoto { get; set; }
		public Gender Gender { get; set; }
		public string? Country { get; set; }
		public string? Region { get; set; }
		public string? Zone { get; set; }
		public string? Wereda { get; set; }
		public string? OrginalLicenseType { get; set; }
		public string? SecondaryLicenseType { get; set; }
		public string? ApplicantAdditionalLiceseType { get; set; }
		public int? ApplicantId { get; set; }
		public bool? IsTransfered { get; set; }

		public string? KebeleName { get; set; }
		public string? HouseNumber { get; set; }
		public string SupplierPlace { get; set; }
		public DateTime IssueDate { get; set; } = DateTime.Today;
		public int IssueDay { get; set; }
		public int IssueMonth { get; set; }
		public int IssueYear { get; set; }
		public int? LastGivenDay { get; set; }
		public int? LastGivenMonth { get; set; }
		public int? LastGivenYear { get; set; }
		public int? LastRenewalDay { get; set; }
		public int? LastRenewalMonth { get; set; }
		public int? LastRenewalYear { get; set; }
		public int? ExpirationDay { get; set; }
		public int? ExpirationMonth { get; set; }
		public int ExpirationYear { get; set; }
		public string? LicenseLevel { get; set; }
		public DateTime? ExpirationDate { get; set; }

		public string? LicenseHeaderPhotoUrl { get; set; }
		public string? LicenseBackgroundPhotoUrl { get; set; }
		public string? LicenseBackground2PhotoUrl { get; set; }
		public string? TrainingCenter { get; set; }
		public string? OldLicenseNumber { get; set; }
		public string? BloodType { get; set; }
		public string? ManagerSignature { get; set; }

		public bool IsTemporary { get; set; }

		public string IssuerFullName { get; set; } = "--";
	}
}



