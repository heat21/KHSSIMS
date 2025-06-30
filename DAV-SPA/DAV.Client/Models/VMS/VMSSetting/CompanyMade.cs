
namespace DAV.Client.Models.VMS.VMSSetting
{
   public class CompanyMade
    {
        public int CompanyMadeId { get; set; }  
        public required string CompanyMadeName { get; set; }
        public required string CompanyMadeLocalName { get; set; }

        public required string CompanyMadeCode { get; set; }
        public int ServiceTypeId { get; set; }//Service Type
        public decimal CompanyMadePoint { get; set; }   

    }
}
