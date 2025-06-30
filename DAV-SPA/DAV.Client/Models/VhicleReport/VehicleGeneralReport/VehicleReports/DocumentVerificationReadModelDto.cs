using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.ReportDtos.VehicleReports.VehicleGeneralReport
{
    public class DocumentVerificationReadModelDto
    {
        public string ?ListTodo { get; set; }
        public string ?Plan { get; set; }
        public string ?Action { get; set; }
        public string ?ActionPercent { get; set; }
        public string ?Description { get; set; }
    }
}
