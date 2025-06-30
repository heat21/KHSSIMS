using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class LetterRequestingRegistrationDto
    {
        public int LetterRequestingRegistrationId { get; set; }
        public string? Code { get; set; }
        public required string Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
       // public int LetterTemplatesId { get; set; }
    }
}
