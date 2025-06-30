using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class KebeleDto
    {
        public int KebeleId { get; set; }
		public int WeredaId { get; set; }

		public string? KebeleCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
    }
}
