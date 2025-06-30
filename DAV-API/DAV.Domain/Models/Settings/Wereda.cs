using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;

namespace DAV.Domain.Models.Settings
{
    public class Wereda : Auditable
    {
        public int WeredaId { get; set; }
		public int ZoneId { get; set; }
		public string? WeredaCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public virtual ICollection<Owner> Owners { get; set; }

    }
}
