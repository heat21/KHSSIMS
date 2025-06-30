using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.Settings
{
    public class EducationLevel
    {
        public int EducationLevelId { get; set; }
        public required string Name { get; set; }

		 // This ensures the Index property is unique
		public required int Index { get; set; }
    }
}
