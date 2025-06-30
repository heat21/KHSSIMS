
using DAV.Domain.Common;

using DAV.Domain.Common;
using DAV.Domain.Common;
using DAV.Domain.Models.Auth;
using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DAV.Domain.Models
{
    // Models/PromotionPolicy.cs
    public class PromotionPolicy:Auditable
    {
        public int Id { get; set; }
        public int FromGrade { get; set; }
        public int ToGrade { get; set; }
        public decimal OverallPassMark { get; set; }
        public string Status { get; set; } = "Draft"; // Active, Draft, Inactive
        public ICollection<SubjectPassMark> SubjectPassMarks { get; set; } = new List<SubjectPassMark>();
    }

  



}
