using DAV.Domain.Models.Assessment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
   
        public class AssessmentTypeDto
        {
            public int AssessmentTypeId { get; set; }

            public required string Name { get; set; }

            public double MaxScore { get; set; }

            public double Weight { get; set; }

          //  public ICollection<Assessment> Assessments { get; set; } = new List<Assessment>();
        }

    }


