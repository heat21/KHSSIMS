using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.LMS.DrivingLicense;

namespace DAV.Domain.Models.LMS.Examination
{
    public class ExamSetting
    {
        public int ExamSettingId { get; set; }
        public required int PassMark { get; set; }
        public required int NumberOfQuestion { get; set; }
        public required int TimeDurationInMinute { get; set; }
    }
}
