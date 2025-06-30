
namespace DAV.Domain.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public decimal Score { get; set; }
        public string LetterGrade { get; set; }

        // Foreign Key
        public int EnrollmentId { get; set; }

        // Relationship
        public Enrollment Enrollment { get; set; }
    }

}
