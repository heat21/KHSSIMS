using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.Settings;
using System.Collections;
using System.Security.Principal;
using static System.Net.Mime.MediaTypeNames;

namespace DAV.Domain.Models.LMS.Examination
{
    public class Question : Auditable
    {
        public int QuestionId { get; set; }
        public required Language Language { get; set; }
        public Difficulty Difficulty { get; set; }

        public required string TextQuestion { get; set; }//textQuestione xamCatogry
		public byte[]?  QuestionImge { get; set; }
		public string? QuestionImageType { get; set; }=string.Empty;
		public int QuestionCategoryId { get; set; }
		public int LicenseTypeId { get; set; }
        public virtual required QuestionCategory QuestionCategory { get; set; }

        public bool ? IsChoice1Image { get; set; }
		public string? Choice1Text { get; set; }
		public byte[]? Choice1Image { get; set; }
         
        public bool ? IsChoice2Image { get; set; }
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
    public class Choice : Auditable
    {
        public int ChoiceId { get; set; }
        public required string Text { get; set; }
        public bool IsCorrect { get; set; }

        public int QuestionId { get; set; }

        public virtual required Question Question { get; set; }
    }
    public enum Language
    {
        Tigrigna,
        Amharic,
        English
    }

	public enum Difficulty
	{
		Easy,
		Medium,
		Hard
	}


}
