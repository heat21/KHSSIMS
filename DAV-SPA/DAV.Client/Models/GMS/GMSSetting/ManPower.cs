using System.ComponentModel.DataAnnotations;

public class ManPower 
    {
        public int ManPowerId { get; set; }
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string WorkPositionName { get; set; }
        public required string MainWorkRole { get; set; }
        public int Quantity { get; set; }
        public required string MinimumEducationLevelRequirement { get; set; }
        public required string Experience { get; set; }
        public int PointFrom100 { get; set; }

    
}

