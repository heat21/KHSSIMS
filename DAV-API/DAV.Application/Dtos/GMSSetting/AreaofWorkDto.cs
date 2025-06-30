using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.GMS
{
    public class AreaofWorkDto
    {
        public int AreaofWorkId { get; set; }
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string GarageAreaGeneralRoomStatus { get; set; }
        public int PointFrom100 { get; set; }
    }
}
