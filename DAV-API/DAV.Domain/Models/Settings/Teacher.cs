using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.Settings
{
    public class Teacher:Auditable
    {
        // Identification
        public int TeacherId { get; set; }
        public required string FirstName { get; set; }
        public required string MiddleName { get; set; }
        public required string LastName { get; set; }
        public Gender Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        //public string? NationalId { get; set; }

        // Contact Information
        public  string? Email { get; set; }
        public  string? PhoneNumber { get; set; }
        public string? Address { get; set; }

        // Employment Information
        //public DateTime HireDate { get; set; } = DateTime.Now;
        //public string? SubjectSpecialization { get; set; }
       /// <summary>
       /// public decimal? Salary { get; set; }
       /// </summary>
      //  public string EmploymentStatus { get; set; } = "Active"; // Active, OnLeave, Retired

        // Navigation Properties (EF Core related)
      //  public virtual List<CurriculumCourse> Courses { get; set; } = new();
        //public virtual Department? Department { get; set; }

        // Read-Only Property
        public string FullName => $"{FirstName} {MiddleName ?? ""} {LastName}".Trim();

        // Methods
        //public int CalculateYearsOfService()
        //{
        //    return (int)((DateTime.Now - HireDate).TotalDays / 365);
        //}

        //public void AssignCourse(CurriculumCourse course)
        //{
        //    if (!Courses.Contains(course))
        //        Courses.Add(course);
        //}
    }
}