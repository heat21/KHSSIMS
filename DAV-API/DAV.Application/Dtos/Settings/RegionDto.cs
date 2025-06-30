using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class RegionDto
    {
        public int RegionId { get; set; }
        public int CountryId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
