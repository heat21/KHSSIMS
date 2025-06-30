using DAV.Domain.Common;
using DAV.Domain.Models.LMS.Examination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
	public class QuestionDto 
	{

		public int QuestionId { get; set; }
		public required Language Language { get; set; }
        public Difficulty Difficulty { get; set; }

        public required string TextQuestion { get; set; }//textQuestione xamCatogry
		public byte[] ?QuestionImge { get; set; }
		public string ?QuestionImageType { get; set; } = string.Empty;
		public int QuestionCategoryId { get; set; }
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
		public bool  IsCommonToAll { get; set; }
        public int Answer { get; set; }





        //public virtual required ICollection<Choice> Choices { get; set; }//





    }
	//public enum Language
	//{
	//	Tigrigna,
	//	Amharic,
	//	English
	//}
}