using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class CountryMadeDto
    {
        public int CountryMadeId { get; set; }
        public required string CountryMadeName { get; set; }
        public required string CountryMadeLocalName { get; set; }
        public required string CountryMadeCode { get; set; }
        public decimal CountryMadePoint { get; set; }
    }
}
