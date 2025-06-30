using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.DrivingLicenseDtos
{
    public class LicenseLevelDto
    {


        public int LicenseLevelId { get; set; }
        public required string Name { get; set; }
        public required string NameEnglish { get; set; }
        public string? Description { get; set; }
    
    }
}








