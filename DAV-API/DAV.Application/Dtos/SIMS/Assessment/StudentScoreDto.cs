using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.SIMS.Assessment
{
    public class StudentScoreDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public double? Score { get; set; }
    }

}
