using DAV.Domain.Models.LMS.DrivingLicense;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public class ExamSettingDto { 

			 public int ExamSettingId { get; set; }
	public required int PassMark { get; set; }
	public required int NumberOfQuestion { get; set; }
	public required int TimeDurationInMinute { get; set; }
}


}
