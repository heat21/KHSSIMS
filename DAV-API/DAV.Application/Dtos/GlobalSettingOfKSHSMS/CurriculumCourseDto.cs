
using System.ComponentModel.DataAnnotations;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Application.Dtos;

namespace DAV.Application.Dtos.GlobalSettingOfKSHSMS
{
    public class CurriculumCourseDto: AuditableDto
    {
        public int Id { get; set; }
        public string SubjectName { get; set; }
        public int GradeLevel { get; set; }
        public string Status { get; set; }
        public int PeriodAllotmentPerWeek { get; set; }

    }
}
