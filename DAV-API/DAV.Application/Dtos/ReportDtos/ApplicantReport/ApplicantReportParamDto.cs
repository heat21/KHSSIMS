using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.ApplicantReport
{
    public class ApplicantReportParamDto
    {
        public DateTime? FromDate { get; set; }
        public DateTime? UpDate { get; set; }
        public int? UpDay { get; set; }
        public int? UpMonth { get; set; }
        public int? UpYear { get; set; }
        public int? FromDay { get; set; }
        public int? FromMonth { get; set; }
        public int? FromYear { get; set; }
        public int? LicenseTypeId { get; set; }
        public int? TrainingcenterId { get; set; }
        public Gender Gender { get; set; }
        public string? UserName { get; set; }
    }
}
