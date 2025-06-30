
using DAV.Client.Models.LMS.ApplicantRegistration;
using DAV.Client.Models.LMS.DrivingLicese;
using DAV.Client.Models.LMS.Examination;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.Examination;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class DriversInformationDto
    {
           public int LicenseId { get; set; }
           public int ApplicantId { get; set; }
         
            public string? FirstName { get; set; }
            public License Licenses { get; set; } = default!;
            public LicenseType CurrentLicenseType { get; set; } = default!;
            public AdditionalLicense CurrentAdditionalLicenseType { get; set; } = default!;
            public Applicant CurrentApplicant { get; set; } = default!;
            public ApplicantAdditionalLicense CurrentApplicantAddtionalLicese { get; set; } = default!;
            public LicenseInjunction CurrentInjunction { get; set; } = default!;
            public LicenseLevel CurrentLicenseLevel { get; set; } = default!;
            public Exam Exams { get; set; } = default!;


            public List<LicenseType> FormerLicenseTypes { get; set; } = new List<LicenseType>();
            public List<LicenseLevel> PreviousLicenseInjunctions { get; set; } = new List<LicenseLevel>();
           public List<Exam> ExamHistory { get; set; } = new List<Exam>();
            public List<AdditionalLicense> PreviousAdditionalLicenseTypes { get; set; } = new List<AdditionalLicense>();
            public List<ApplicantAdditionalLicense> PreviousApplicantAdditionalLicenseTypes { get; set; } = new List<ApplicantAdditionalLicense>();
        }
    }


