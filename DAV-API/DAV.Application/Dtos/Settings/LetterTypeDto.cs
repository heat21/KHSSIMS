using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class LetterTypeDto
    {
        public int LetterTypeId { get; set; }
        public string? LetterTypeCode { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        
    }
}
