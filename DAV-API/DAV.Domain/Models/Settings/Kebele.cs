using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.Settings
{
   public class Kebele : Auditable
    {
        public int KebeleId { get; set; }
		public int WeredaId { get; set; }

		public string? KebeleCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public virtual ICollection<Owner> Owners { get; set; }

    }
}
