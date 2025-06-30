using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class MinorDto
    {
        public int MinorId { get; set; }
        public string? MinorCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public int MajorId { get; set; }
        
    }
}
