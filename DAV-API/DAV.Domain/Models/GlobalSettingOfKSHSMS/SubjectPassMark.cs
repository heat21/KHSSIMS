
using DAV.Domain.Common;

namespace DAV.Domain.Models
{
    public class SubjectPassMark:Auditable
    {
        public int Id { get; set; }
        public string SubjectName { get; set; } = string.Empty;
        public decimal PassMark { get; set; }
        public int PromotionPolicyId { get; set; }
        public PromotionPolicy PromotionPolicy { get; set; } = null!;
        public int CurriculumCourseId { get; set; }
        public CurriculumCourse CurriculumCourse { get; set; }
    }
}
