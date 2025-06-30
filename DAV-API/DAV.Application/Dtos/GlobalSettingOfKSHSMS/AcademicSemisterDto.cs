using DAV.Application.Dtos;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.GMSSetting;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models
{
    public class SemesterDto:AuditableDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // ✅ Fix here
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime? RegistrationOpen { get; set; }
        public DateTime? RegistrationClose { get; set; }
        public DateTime? WithdrawalDeadline { get; set; }
        public DateTime? ReadmissionDeadline { get; set; }
        //public Guid FiscalYearId { get; set; }
    }

}
