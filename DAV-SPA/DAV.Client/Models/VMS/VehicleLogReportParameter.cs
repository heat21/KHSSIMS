using DAV.Client.Models.Common;
using DAV.Client.Models.Settings;
using System.ComponentModel.DataAnnotations;

namespace Models.VMS
{
	public class VehicleLogReportParameter
	{
       
        public DateTime FromDate { get; set; } = DateTime.Now;
        public DateTime UpDate { get; set; } = DateTime.Now;
        public PaymentCategory Category { get; set; } = 0;
    }
   
}
