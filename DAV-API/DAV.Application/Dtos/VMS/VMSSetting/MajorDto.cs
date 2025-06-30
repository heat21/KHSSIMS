using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class MajorDto
    {
        public int MajorId { get; set; }
        public required string MajorCode { get; set; }
        public string? Code { get; set; }
        public string? LocalLanguageCode { get; set; }
        public required string ServiceType { get; set; }
        public string? LocalLanguageService { get; set; }
        public int Digits { get; set; }
        public string? Prefix { get; set; }
        public bool? HasMinor { get; set; }

    }
}
