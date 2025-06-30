using System.ComponentModel.DataAnnotations;

public class Material
    {
        public int MaterialId { get; set; }
        public int GarageTypeId { get; set; }
        public int RolNumber { get; set; }
        public required string ListofMaterial { get; set; }
        public int Quantity { get; set; }
        public int PointFrom100 { get; set; }

    
}
