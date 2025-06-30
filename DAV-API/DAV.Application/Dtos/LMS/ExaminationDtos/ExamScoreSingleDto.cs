using DAV.Domain.Models.LMS;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.LMS.ApplicantRegistration.Applicant;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public class ExamScoreSingleDto
    {
        public int ApplicantId { get; set; }
        public string? FullNameLocal { get; set; }
        public string? FullNameEnglish { get; set; }
        public int ?Year { get; set; }
        public int ?Month { get; set; }
        public int ?Date { get; set; }
		public Gender Gender { get; set; }
		public string? ApplicantPhoto { get; set; }
        public  DateTime BirthDate { get; set; }
        public  string ?BirthPlace { get; set; }
        public DateTime RegistrationDate { get; set; }
        public required string PhoneNumber { get; set; }
        // public required Nationality Nationalty { get; set; }
        public required string Email { get; set; }
        public int? RegistrationDay { get; set; }
        public int? RegistrationMonth { get; set; }
        public int? RegistrationYear { get; set; }
        public string? HouseNumber { get; set; }
        public string? KebeleName { get; set; }
        public required int ExamDay { get; set; }
        public required int ExamMonth { get; set; }
        public required int ExamYear { get; set; }
        public ApprovalStatus Approval { get; set; }
        public ExamStatus TheoreticalExam { get; set; }
        public Language Language { get; set; }
        public BloodType Blood { get; set; }
        public Decimal ThoereticalScore { get; set; }
        public Decimal PracticalScore { get; set; }
        public  string? TrainingCenter { get; set; }
        public string? Country { get; set; }
        public string? Region { get; set; } 
        public string? Zone { get; set; }
        public string? Wereda { get; set; }
        public string? EducationLevel { get; set; }
        public string? LicenseLevel { get; set; }
        public string ?LicenseType { get; set; }
        public string? ExamPlace { get; set; }
        public string? PracticalExamPlace { get; set; }
        public string? VerifiedBy { get; set; }
        public int ?VerificationDay { get; set; }
        public int ?VerificationMonth { get; set; }
        public int ?VerificationYear { get; set; }
        public int NumberOfFials { get; set; }
        public int ThoeryNumberFails { get; set; }
        public  int PracticalExamDay { get; set; }
        public  int PracticalExamMonth { get; set; }
        public  int PracticalExamYear { get; set; }
        public int? Age { get; set; }
        public string? HealthCheckUp { get; set; }
        public DateTime? TriningTimeFrom { get; set; }
        public int? TriningTimefromDay { get; set; }
        public int? TriningTimefromMonth { get; set; }
        public int? TriningTimefromYear { get; set; }
        public DateTime? TriningTimeUpTo { get; set; }
        public int? TriningTimeUpToDay { get; set; }
        public int? TriningTimeUpToMonth { get; set; }
        public int? TriningTimeUpToYear { get; set; }
        public string? VerifiedByFullName { get; set; }
        public string? RegistredFullName { get; set; }


    }
}
