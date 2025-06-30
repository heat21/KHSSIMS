using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
  public class ExamStartDto
	{
		public int ApplicantId { get; set; }
		  
		public int ExamId { get; set; }
		public int QuestionId { get; set; }
		public int ExamDetailId { get; set; }
		public int LicenseLevelId { get; set; }
		public int ExamScheduleId { get; set; }
		public int ExamSettingId { get; set; }
		public int ApplicantExamScheduleId { get; set; }
		public Language Language { get; set; }


	}
	public class SelectedQuestionDto
	{
		public int QuestionId { get; set; }
		public int Answer { get; set; }
	}

	public class ExamStartRequestDto
	{
		public int ApplicantId { get; set; }
		public Language Language { get; set; }
	}

   
		public class ExamStartResponseDto 
	{
		public int ApplicantId { get; set; }
		public int ExamId { get; set; }
		public Language Language { get; set; }
		public string ?FullName { get; set; }
		public string ?ApplicantPhoto { get; set; }
		public string LicenseType { get; set; }
		public ThoeryExamType ThoeryExamType { get; set; }
	}
}

