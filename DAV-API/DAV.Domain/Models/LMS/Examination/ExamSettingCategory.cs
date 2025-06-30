using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination
{
    public class ExamSettingCategory
    {
        public int ExamSettingCategoryId { get; set; }
        public int QuestionCategoryId { get; set; }
        public int LicenseTypeId { get; set; }
        public required int NumberOfQuestion { get; set; }
       // public int ExamSettingId { get; set; }
		public virtual required QuestionCategory QuestionCategory { get; set; }
		//public required virtual ExamSetting ExamSetting { get; set; }
    }
}
