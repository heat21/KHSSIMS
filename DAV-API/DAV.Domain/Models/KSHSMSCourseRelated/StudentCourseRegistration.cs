
using DAV.Domain.Common;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using System.ComponentModel.DataAnnotations;

namespace DAV.Domain.Models
{
    public class StudentCourseRegistration : Auditable
    {
        public int Id { get; set; }
      
        [Required]
        public int StudentBioId { get; set; }

        [Required]
        public int CurriculumCourseId { get; set; }

        [Required]
        public int SemesterId { get; set; }

        [Required]
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Approved, Rejected, Completed

        // Navigation properties
        public StudentBio StudentBio { get; set; }
        public CurriculumCourse CurriculumCourse { get; set; }
        public Semester Semester { get; set; }
        public int StudentSectionId { get; set; }
        public StudentSection StudentSection { get; set; }

        // New property to track section context
      
    }

    // RegistrationViewModel.cs
    public class RegistrationViewModel
    {
        [Required]
        [Display(Name = "Student")]
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "Grade Level")]
        [Range(1, 13)]
        public int GradeLevel { get; set; }

        [Required]
        [Display(Name = "Semester")]
        public int SemesterId { get; set; }

        // Add this property
        public IEnumerable<Semester> AvailableSemesters { get; set; } = new List<Semester>();
        // or
        //public ICollection<Semester> AvailableSemesters { get; set; } = new List<Semester>();
        public List<CurriculumCourse> AvailableCourses { get; set; } = new();
        public List<int> SelectedCourseIds { get; set; } = new();
    }
}
