using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;

namespace DAV.Domain.Models.VMS.VMSSetting
{
   public class CompanyMade:Auditable
    {
        public int CompanyMadeId { get; set; }  
        public required string CompanyMadeName { get; set; }
        public required string CompanyMadeLocalName { get; set; }
        public required string CompanyMadeCode { get; set; }
        public int ServiceTypeId { get; set; }
        public virtual required ServiceType ServiceType { get; set; }
        public decimal CompanyMadePoint { get; set; }   
    }
}
