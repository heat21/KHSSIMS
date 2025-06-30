using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.VMS;
namespace DAV.Application.Dtos.VMS
{
    public class VehicleInjunctionReasonDto
    {
        public int VehicleInjunctionReasonId { get; set; }
        public int InjunctionReasonCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
