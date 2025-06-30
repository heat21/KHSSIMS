using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class EducationLevelDto
    {
        public int EducationLevelId { get; set; }
        public required  string Name { get; set; }
        public required int Index { get; set; }
    }
}
