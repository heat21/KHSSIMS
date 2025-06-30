using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public class ExamScoreDto
    {
        public int ExamId { get; set; }
        public int ExamDay { get; set; }
        public int ExamMonth { get; set; }
        public int ExamYear { get; set; }
        public string? ExamType { get; set; }
        public string? ExamShift { get; set; }
        public string? ExamPlace { get; set; }
        public string? TrainingCenter { get; set; }
        public string? LicenseType { get; set; }
        public List<ApplicantExam> Applicants { get; set; } = new List<ApplicantExam>();

    }
    public class ApplicantExam
    {
        public int ApplicantId { get; set; }
        public string? FullName { get; set; }
        public decimal Score { get; set; }
        public string ? ExamStatus { get; set; }
        public string? TrainingCenter { get; set; }
        public string? LicenseType { get; set; }
    }


}
