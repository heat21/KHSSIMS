using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ExaminationDtos
{
    public class ExamPlaceDto
    {
        public int ExamPlaceId { get; set; }
        public required string Place { get; set; }
    }
}
