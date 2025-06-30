using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;

namespace DAV.Domain.Models.Settings
{
    public class Zone : Auditable
    {
        public int ZoneId { get; set; }
		public int RegionId { get; set; }
		public string? ZoneCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public virtual ICollection<Owner> Owners { get; set; }


    }
}
