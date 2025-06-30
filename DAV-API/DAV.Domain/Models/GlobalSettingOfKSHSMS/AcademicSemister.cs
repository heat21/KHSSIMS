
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
    public class Semester:Auditable
    {
        public int Id { get; set; }
        public string Name { get; set; } // e.g., "Fall 2023"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime RegistrationOpen { get; set; }
        public DateTime RegistrationClose { get; set; }
        public DateTime WithdrawalDeadline { get; set; }
        public DateTime ReadmissionDeadline { get; set; }
        public List<Period> Periods { get; set; } = new();
        public int FiscalYearId { get; set; }
        public FiscalYear FiscalYear { get; set; }
    }
}
