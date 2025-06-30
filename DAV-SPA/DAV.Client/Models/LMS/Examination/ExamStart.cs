using System.ComponentModel.DataAnnotations;
namespace DAV.Client.Models.LMS.ApplicantRegistration
{ 
    
    public class SelectedQuestion {
        public int QuestionId { get; set; }
        public int Answer { get; set; }
    }

    public class ExamStartRequest
    {
        public int ApplicantId { get; set; }
        public Language Language { get; set; }
    }

    public class ExamStartResponseDto
    {
        public int ApplicantId { get; set; }
        public int ExamId { get; set; }
        public Language Language { get; set; }
        public string? FullName { get; set; }
        public string? ApplicantPhoto { get; set; }
        public string LicenseLevel { get; set; }
        public ThoeryExamType ThoeryExamType { get; set; }
    }

    public enum Language
    {
        Tigrigna,
        Amharic,
        English
    }
}


