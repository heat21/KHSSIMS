using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;

namespace DAV.Domain.Models.Settings
{
   public class LetterType : Auditable
    {
        public int LetterTypeId { get; set; }
        public required string LetterTypeCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }


    }
}
