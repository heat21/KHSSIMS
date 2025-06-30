using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.Settings
{
    public class Country : Auditable
    {
        public int CountryId { get; set; }
        public string? CountryCode { get; set; }
        public string? NationalityCode { get; set; }
        public string? CountryDescription { get; set; }
        public string? CountryLocalLanguageDescription { get; set; }
        public string? NationalityDescription { get; set; }
        public string? NationalityLocalLanguageDescription { get; set; }
        public virtual ICollection<Owner> Owners { get; set; }

    }
}
