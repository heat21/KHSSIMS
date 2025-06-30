
using DAV.Domain.Common;
using DAV.Application.Dtos.Auth;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.GMSSetting;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Application.Dtos;

namespace DAV.Domain.Models
{
    public class PeriodDto:AuditableDto
    {
        public int Id { get; set; }
        public string Name { get; set; }  // e.g., "Month 1", "Week 1-4"
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsExamPeriod { get; set; }
        public bool IsWithdrawalPeriod { get; set; }
        public bool IsReadmissionPeriod { get; set; }
    }
}
