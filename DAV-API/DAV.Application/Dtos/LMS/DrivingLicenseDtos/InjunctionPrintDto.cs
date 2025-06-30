using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class InjunctionPrintDto
    {
        public int LicenseId { get; set; }
        public string? LicenseType { get; set; }
        public string ?LicenseLevel { get; set; }
        public int LatterDay { get; set; }
        public int LatterMonth { get; set; }
        public int LatterYear { get; set; }  
        public int InjuctionDay { get; set; }
        public int InjuctionMonth { get; set; }
        public int InjuctionYear { get; set; }    
        public int InjuctionLatterDay { get; set; }
        public int InjuctionLatterMonth { get; set; }
        public int InjuctionLatterYear { get; set; }
        public StatusOfInjunction? InjunctionStatus { get; set; }
        public string? InjunctionDuration { get; set; }
        public string? InjunctionRemark { get; set; }
    }
}
