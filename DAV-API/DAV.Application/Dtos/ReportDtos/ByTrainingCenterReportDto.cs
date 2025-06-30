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
    public class ByTrainingCenterDto
    {       
        public required string FullName{ get; set; }
        public Gender Gender{ get; set; }
        public bool  Description{ get; set; }
        public int RegistrationNumber{ get; set; }
        public int ScheduleDay{ get; set; }
        public int ScheduleMonth{ get; set; }
        public int ScheduleYear{ get; set; }

    }
}
