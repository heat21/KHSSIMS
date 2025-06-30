
using System.ComponentModel.DataAnnotations;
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

namespace DAV.Application.Dtos.GlobalSettingOfKSHSMS
{
    public class SubjectPassMarkDto:AuditableDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Subject name is required")]
        public string SubjectName { get; set; } = string.Empty;

        [Required]
        [Range(0, 100, ErrorMessage = "Pass mark must be between 0 and 100")]
        public double PassMark { get; set; }
        public int CurriculumCourseId { get; set; }
    }
}
