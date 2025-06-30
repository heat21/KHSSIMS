
namespace DAV.Domain.Models
{
  
        public class Department
        {
            public int Id { get; set; }
            public string Name { get; set; }

            // Head of Department (HOD) relationship (1:1 with Instructor)
            public int? HeadOfDepartmentId { get; set; }
            public Instructor HeadOfDepartment { get; set; }

            public ICollection<Course> Courses { get; set; }
        }
    }

