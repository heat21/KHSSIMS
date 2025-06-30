using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Common;

namespace DAV.Domain.Models.Settings
{
    public class LetterRequestingRegistration : Auditable
    {
        public int LetterRequestingRegistrationId {  get; set; }
        public string? Code { get; set; }
        public required string Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public virtual ICollection<LetterTemplates> LetterTemplates { get; set; }




    }
}
