
using DAV.Domain.Common;
using DAV.Domain.Common;
using DAV.Domain.Models.Auth;
using DAV.Domain.Models.GMS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;

namespace DAV.Domain.Models
{
    public class FiscalYear:Auditable
    {
        public int Id { get; set; }
        public string Name { get; set; } // e.g., "2023-2024"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public FiscalYearStatus Status { get; set; }
        public List<Semester> Semesters { get; set; } = new();

        public void UpdateStatus()
        {
            var today = DateTime.Today;
            Status = today < StartDate ? FiscalYearStatus.Future
                     : today > EndDate ? FiscalYearStatus.Closed
                     : FiscalYearStatus.Open;
        }
    }
}
