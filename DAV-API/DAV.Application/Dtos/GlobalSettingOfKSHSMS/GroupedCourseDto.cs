
using DAV.Domain.Common;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.GMSSetting;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Application.Dtos;
using DAV.Application.Dtos.GlobalSettingOfKSHSMS;

namespace DAV.Application.Dtos.GlobalSettingOfKSHSMS
{
    // Add this to Application.Dtos
    public class CurriculumCoursesByGradeDto
    {
        public int GradeLevel { get; set; }
        public List<CurriculumCourseDto> Courses { get; set; } = new();
    }
}
