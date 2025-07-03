
using DAV.Domain.Common;
using DAV.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos

{
    // StudentRegistrationRequestDto.cs
    public class StudentRegistrationRequestDto : AuditableDto
    {
        [Required(ErrorMessage = "Student ID is required")]
        public int StudentBioId { get; set; }

        [Required(ErrorMessage = "Grade level is required")]
        [Range(1, 13, ErrorMessage = "Grade level must be between 1 and 13")]
        public int GradeLevel { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        public int SemesterId { get; set; }

        [Required(ErrorMessage = "At least one course must be selected")]
        [MinLength(1, ErrorMessage = "At least one course must be selected")]
        public List<int> CurriculumCourseIds { get; set; } = new();
    }

}
