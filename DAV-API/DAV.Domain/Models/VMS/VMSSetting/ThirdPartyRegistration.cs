using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class ThirdPartyRegistration : Auditable
    {
        public int ThirdPartyRegistrationId { get; set; }
        public required string Code { get; set; }= string.Empty;
        public required string Name { get; set; }=string.Empty;
        // public required string CategoryCode { get; set; }
       
        public int ThirdPartyCategoryId { get; set; }
		public virtual required ThirdPartyCategory Category { get; set; }
	}
}
