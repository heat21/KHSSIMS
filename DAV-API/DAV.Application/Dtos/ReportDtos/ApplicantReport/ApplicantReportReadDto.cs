using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.ApplicantReport
{
    public class ApplicantReportReadDto
    {
        public string? CreatedBy { get; set; }
        public int? ApplicantId { get; set; }
        public int? LicenseTypeId { get; set; }
        public string? LicenseType { get; set; }
        public string? Trainingceter { get; set; }
        public string? FullName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Gender Gender { get; set; }
    }
}
