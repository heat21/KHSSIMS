using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.SIMS.StudentRegistration
{
    public class StudentReAdmissionDto
    {
        public int StudentReAdmissionId { get; set; }
        public required string  MinuteNumber { get; set; }  // referance number of  allowed from  managment
    }
}
