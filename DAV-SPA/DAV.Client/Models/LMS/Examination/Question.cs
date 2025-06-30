using DAV.Client.Models.LMS.ApplicantRegistration;
using System.Security.AccessControl;

namespace DAV.Client.Models.LMS.Examination
{
    public class Question
    {
        public int QuestionId { get; set; }

			public  Language Language { get; set; }
			//public Difficulty Difficulty { get; set; }
			public  string TextQuestion { get; set; }//textQuestione xamCatogry
            public byte[]? QuestionImge { get; set; }
        //public string? QuestionImageType { get; set; }
        public int QuestionCategoryId { get; set; }
        //public virtual required QuestionCategory QuestionCategory { get; set; }
          public int LicenseTypeId { get; set; }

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
		public bool IsCommonToAll { get; set; } = true;
		public int Answer { get; set; } = 0;

    }
	//public enum Language
	//{
	//	Tigrigna,
	//	Amharic,
	//	English
	//}
}
	