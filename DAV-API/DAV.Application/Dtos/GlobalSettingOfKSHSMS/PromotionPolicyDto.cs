
using DAV.Domain.Common;
using System.ComponentModel.DataAnnotations;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.GMSSetting;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using DAV.Domain.Common;
using DAV.Domain.Models;
namespace DAV.Application.Dtos.GlobalSettingOfKSHSMS
{
    // DTOs/PromotionPolicyDto.cs
    public class PromotionPolicyDto: AuditableDto
    {
        public int Id { get; set; }

        [Required]
        [Range(1, 12, ErrorMessage = "Grade must be between 1 and 12")]
        public int FromGrade { get; set; }

        [Required]
        [Range(1, 12, ErrorMessage = "Grade must be between 1 and 12")]
        public int ToGrade { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Pass mark must be between 0 and 100")]
        public double OverallPassMark { get; set; }

        public List<SubjectPassMarkDto> SubjectPassMarks { get; set; } = new();

        [Required]
        public string Status { get; set; } = "Draft"; // Active, Draft, Inactive
    }

    // DTOs/SubjectPassMarkDto.cs
   
}
