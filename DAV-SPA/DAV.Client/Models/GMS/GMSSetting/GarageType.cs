using System.ComponentModel.DataAnnotations;

public class GarageType 
    {
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string TypeofGarage { get; set; }
        public required string Category { get; set; }

    
}
