namespace DAV.Client.Models.LMS.Examination
{
	public class ExamQuestionDto
	{
		public int ExamDetailId { get; set; }
		public int QuestionId { get; set; }
		public int Answer { get; set; }
		public int UserAnswer { get; set; }
		public string TextQuestion { get; set; } = "";
		//public required string IsCommonToAll { get; set; }
		public byte[]? QuestionImge { get; set; }
	   
		public virtual List<ExamQuestionChoiceDto> Choices { get; set; } = new List<ExamQuestionChoiceDto>();

	}
	public class ExamQuestionChoiceDto
	{
		public int ChoiceId { get; set; }
		
		public bool? IsChoice1Image { get; set; }
		public string? Choice1Text { get; set; }
		public byte[]? Choice1Image { get; set; }

		public bool? IsChoice2Image { get; set; }
		public string? Choice2Text { get; set; }
		public byte[]? Choice2Image { get; set; }

		public bool? IsChoice3Image { get; set; }
		public string? Choice3Text { get; set; }
		public byte[]? Choice3Image { get; set; }

		public bool? IsChoice4Image { get; set; }
		public string? Choice4Text { get; set; }
		public byte[]? Choice4Image { get; set; }

		public bool? IsChoice5Image { get; set; }
		public string? Choice5Text { get; set; }
		public byte[]? Choice5Image { get; set; }
	
		// public int CurrentQuestion { get; set; } = 0;

	}
	public class ExamAnswerDto
	{
		public int ExamDetailId { get; set; }
		public int? UserAnswer { get; set; }
        public int? Minutes { get; set; }
    }
    public class ExamResultDto
    {
        public int ExamId { get; set; }
        public decimal Score { get; set; }
        public bool IsPassed { get; set; }
        public decimal PassMark { get; set; }
    }

}
