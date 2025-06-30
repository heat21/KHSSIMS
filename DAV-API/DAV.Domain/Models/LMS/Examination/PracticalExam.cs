using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System.ComponentModel.DataAnnotations;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.Examination.Schedule;


namespace DAV.Domain.Models.LMS.Examination
{
    public class PracticalExam : Auditable
    {

        public int PracticalExamId { get; set; }
        public int ExamPlaceId { get; set; }
       // public required string ExamPlace { get; set; }
        public required int ExamDay { get; set; }
		public required int ExamMonth { get; set; }
		public required int ExamYear { get; set; }
		public decimal Score { get; set; }
		public int NumberFails { get; set; }
		public   string ? VerifiedBy { get; set; }
		public   DateTime?  VerificatinDate { get; set; }
        public int? VerficationDay { get; set; }
        public  int ?VerficationMonth { get; set; }
        public int? VerficationYear { get; set; }
        public required DateTime ExamDate { get; set; }
       public ExamStatus ExamStatus { get; set; }
        public int LicenseTypeId { get; set; }
        public int ApplicantId { get; set; }
      

	}

 
   
  
  

}
