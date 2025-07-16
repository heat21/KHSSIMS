using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.SIMS.Assessment
{
    public class TeacherDto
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
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Trim();

    
    }
}
