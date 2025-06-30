using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ReportDtos
{
    public class GenderParam
    {        
        public  DateTime? DateFrom { get; set; }
        public  DateTime? DateTo { get; set; }
		public int ?FromDay { get; set; }
		public int? FromMonth { get; set; }
		public int? FromYear { get; set; }
		public int ?DayTo { get; set; }
		public int ?MonthTo { get; set; }
		public int ?YearTo { get; set; }
		public int ?LicenseTypeId { get; set; }
        public int ?ExamShiftId{ get; set; }
        public int? ExamPlaceId{ get; set; }
        public ExamType ?ExamType { get; set; }
		public Gender? Gender { get; set; } // New gender filter
	}
}
