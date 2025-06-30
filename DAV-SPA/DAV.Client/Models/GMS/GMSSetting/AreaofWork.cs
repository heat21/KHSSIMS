using System.ComponentModel.DataAnnotations;

public class AreaofWork 
    {
        public int AreaofWorkId { get; set; }
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string GarageAreaGeneralRoomStatus { get; set; }
        public int PointFrom100 { get; set; }
    
}
