
using DAV.Domain.Common;
using DAV.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos

{
    public class FiscalYearDto:AuditableDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public FiscalYearStatus Status { get; set; }
        public List<SemesterDto> Semesters { get; set; }

        public FiscalYearDto(int id, string name, DateTime start, DateTime end, FiscalYearStatus status, List<SemesterDto> semesters)
        {
            Id = id;
            Name = name;
            StartDate = start;
            EndDate = end;
            Status = status;
            Semesters = semesters;
        }

        public FiscalYearDto() { }
    }

}
