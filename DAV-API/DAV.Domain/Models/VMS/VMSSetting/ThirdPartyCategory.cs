using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class ThirdPartyCategory : Auditable
    {
        public int ThirdPartyCategoryId { get; set; }
        public required string CategoryCode { get; set; }
        public required string CategoryDescription { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public virtual ICollection<ThirdPartyRegistration> ThirdPartyRegistrations{ get; set; }

	}
}
