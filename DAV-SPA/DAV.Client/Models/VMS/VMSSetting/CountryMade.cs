
namespace DAV.Client.Models.VMS.VMSSetting
{
    public class CountryMade
    {
        public int CountryMadeId { get; set; }
        public required string CountryMadeName { get; set;}
        public required string CountryMadeCode { get; set;} 
        public decimal CountryMadePoint { get; set;}
        public required string CountryMadeLocalName { get; set; }


    }
}
