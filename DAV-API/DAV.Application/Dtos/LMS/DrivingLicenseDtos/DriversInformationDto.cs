using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Application.Dtos.Settings;
using DAV.Application.Dtos.VMS;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.VMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class DriversInformationDto: AuditableDto
    {
           public int LicenseId { get; set; }
           public int ApplicantId { get; set; }
         
            public string? FirstName { get; set; }
            public LicenseDto Licenses { get; set; } = default!;
            public LicenseTypeDto CurrentLicenseType { get; set; } = default!;
            public AdditionalLicenseDto CurrentAdditionalLicenseType { get; set; } = default!;
            public ApplicantDto CurrentApplicant { get; set; } = default!;
            public ApplicantAdditionalLicenseDto CurrentApplicantAddtionalLicese { get; set; } = default!;
            public LicenseInjunctionDto CurrentInjunction { get; set; } = default!;
            public LicenseLevelDto CurrentLicenseLevel { get; set; } = default!;
            public ExamDto Exams { get; set; } = default!;


            public List<LicenseTypeDto> FormerLicenseTypes { get; set; } = new List<LicenseTypeDto>();
            public List<LicenseLevelDto> PreviousLicenseInjunctions { get; set; } = new List<LicenseLevelDto>();
            public List<LicenseDto> PreviousLicense { get; set; } = new List<LicenseDto>();
            public List<ExamDto> ExamHistory { get; set; } = new List<ExamDto>();
            public List<AdditionalLicenseDto> PreviousAdditionalLicenseTypes { get; set; } = new List<AdditionalLicenseDto>();
            public List<ApplicantAdditionalLicenseDto> PreviousApplicantAdditionalLicenseTypes { get; set; } = new List<ApplicantAdditionalLicenseDto>();
        }
    }


