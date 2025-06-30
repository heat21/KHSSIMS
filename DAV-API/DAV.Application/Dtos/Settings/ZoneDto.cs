using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public record ZoneDto(int ZoneId, int RegionId, string ZoneCode = null!, string Description = null!, 
        string LocalLanguageDescription = null!);


    /*{
        public int ZoneId { get; set; }
        public int RegionId { get; set; }
        public string? ZoneCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
    */
}
