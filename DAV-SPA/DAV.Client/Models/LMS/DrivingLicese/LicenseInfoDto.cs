using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class LicenseInfoDto
    {
        public int LicenseId { get; set; }
        public int ApplicantId { get; set; }
        public int? LicenseTypeId { get; set; }
        public int? AdditionalLicenseId { get; set; }
      

        public DateTime? IssueDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string? FristName { get; set; }
        public string? FristNameEnglish { get; set; }
        public string? KebeleName { get; set; }
      
        public string? CreatedBY { get; set; }
        public string? FullName { get; set; }
    
        public string? PhoneNumber { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
