using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.VMS.VMSSetting
{
    public class Minor : Auditable
    {
        public int MinorId { get; set; }
        public string? MinorCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        //public int MajorId { get; set; }
        //public virtual Major? Major { get; set; }
    }
}
