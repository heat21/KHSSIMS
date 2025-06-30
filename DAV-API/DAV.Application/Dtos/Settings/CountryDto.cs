using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class CountryDto
    {
        public int CountryId { get; set; }
        public String? CountryCode { get; set; }
        public string? NationalityCode { get; set; }
        public string? CountryDescription { get; set; }
        public string? CountryLocalLanguageDescription { get; set; }
        public string? NationalityDescription { get; set; }
        public string? NationalityLocalLanguageDescription { get; set; }
     
    }
}
