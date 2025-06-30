using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos
{
	public record AccidentTypeDto(int AccidentTypeId, string AccidentTypeName = null!);
}
