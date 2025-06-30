using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.Examination
{
    public class QuestionCategory : Auditable
    {
        public int QuestionCategoryId { get; set; }
        public required string Name { get; set; }
    }
}
