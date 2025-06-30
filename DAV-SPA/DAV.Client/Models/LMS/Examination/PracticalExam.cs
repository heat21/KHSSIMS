using DAV.Domain.Models.LMS.ApplicantRegistration;
using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.LMS.Examination
{
	public class PracticalExam
	{
        public int PracticalExamId { get; set; }
        
        public int ExamPlaceId { get; set; }
        public required int ExamDay { get; set; }
        public required int ExamMonth { get; set; }
        public required int ExamYear { get; set; }
        public decimal Score { get; set; }
        public int NumberFails { get; set; }
        
        public string? VerifiedBy { get; set; }
        public DateTime? VerificatinDate { get; set; }
        public int? VerficationDay { get; set; }
        public int? VerficationMonth { get; set; }
        public int? VerficationYear { get; set; }
        public required DateTime ExamDate { get; set; }
        public ExamStatus ExamStatus { get; set; }
        public int ApplicantId { get; set; }
        public virtual Applicant? Applicant { get; set; }
        public string? FullNames { get; set; }
        public int LicenseTypeId { get; set; }
        public string? CreatedBy { get; set; } = string.Empty;
        public string? ModifiedBy { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ModifiedDate { get; set; }

    }
}
