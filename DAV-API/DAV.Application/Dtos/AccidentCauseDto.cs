using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos
{
    public record AccidentCauseDto(int AccidentCauseId, string AccidentCauseName = null!);
}
