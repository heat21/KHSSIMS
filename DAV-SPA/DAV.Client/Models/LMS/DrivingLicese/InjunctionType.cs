using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.Models.LMS.DrivingLicense
{
    public class InjunctionType
    {
        public int InjunctionTypeId { get; set; }

        public required string Name { get; set; }// local language

    }
}