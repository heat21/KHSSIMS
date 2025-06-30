using DAV.Application.Dtos.LMS.ApplicantRegistrationDtos;
using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public class PracticalExamDto:AuditableDto
    {

        public int PracticalExamId { get; set; }
        //public required string ExamPlace { get; set; }
        public int ExamPlaceId { get; set; }
        public required int ExamDay { get; set; }
        public required int ExamMonth { get; set; }
        public required int ExamYear { get; set; }
        public decimal Score { get; set; }
        public int NumberFails { get; set; }
        public int LicenseTypeId { get; set; }
        public  string? VerifiedBy { get; set; }
        public  DateTime? VerificatinDate { get; set; }
        public  int? VerficationDay { get; set; }
        public  int? VerficationMonth { get; set; }
        public  int? VerficationYear { get; set; }
        public required DateTime ExamDate { get; set; }
        public ExamStatus ExamStatus { get; set; }
        public int ApplicantId { get; set; }
        public string? VerifiedByFullName { get; set; }
        public string? RegistredFullName { get; set; }

    }
}
