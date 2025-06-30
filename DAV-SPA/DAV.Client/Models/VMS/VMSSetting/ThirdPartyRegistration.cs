
namespace DAV.Client.Models.VMS.VMSSetting
{
    public class ThirdPartyRegistration
    {
        public int ThirdPartyRegistrationId { get; set; }
        public required string Code { get; set; }
        public  string? Name { get; set; }
        public int ThirdPartyCategoryId { get; set; }//Name 

    }
}
