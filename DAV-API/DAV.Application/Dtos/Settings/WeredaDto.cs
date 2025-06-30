using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class WeredaDto
    {
        public int WeredaId { get; set; }
        public int ZoneId { get; set; }
        public string? WeredaCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
