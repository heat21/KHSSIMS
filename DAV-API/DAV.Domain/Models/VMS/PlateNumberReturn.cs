using DAV.Domain.Common;

namespace DAV.Domain.Models.VMS
{
     public class PlateNumberReturn:Auditable
    {
        public int PlateNumberReturnId { get; set; }
        public DateTime ActualPlateNumberReturnDate { get; set; }// If the Actual return date
                                                           // is passed penalty payment
        public int PlateNumberIssuanceId { get; set; }
        public virtual required PlateNumberIssuance PlateNumberIssuance { get; set; }
    
    }
}
