using DAV.Domain.Models.VMS.VMSSetting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.VMS.VMSSetting
{
    public class ThirdPartyRegistrationDto
    {
        public int ThirdPartyRegistrationId { get; set; }
        public required string Code { get; set; }
        public required string Name { get; set; }
        // public required string CategoryCode { get; set; }
        //public virtual required ThirdPartyCategory Category { get; set; }
        public int ThirdPartyCategoryId { get; set; }

    }
}
