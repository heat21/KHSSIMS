using DAV.Client.Models.Settings;
using DAV.Domain.Models.LMS.DrivingLicense;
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
        public int? LIcenseTypeId { get; set; }
        public int? LicenseType { get; set; }
        public string? FullName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public Gender Gender { get; set; }
    }
}
