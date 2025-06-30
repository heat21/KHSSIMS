using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
   public class ThirdPartyCategoryDto
    {
        public required int ThirdPartyCategoryId { get; set; }
        public required string CategoryCode { get; set; }
        public required string CategoryDescription { get; set; }
        public required string LocalLanguageDescription { get; set; }
        }
}
