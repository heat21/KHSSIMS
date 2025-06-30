using DAV.Client.Models.Common;
using DAV.Client.Models.Settings;

namespace DAV.Client.Models.PaymentMgmt
{
	public class PaymentReportParameter
	{
        public DateTime Start { get; set; } = DateTime.Now;
        public DateTime End { get; set; } = DateTime.Now;
        public PaymentStatusType Status { get; set; }
        public PaymentCategory Category { get; set; }
        public int PaymentOrderTypeId { get; set; }
    }
    public enum PaymentStatusType
    {
        Paid,
        Waiting,
        All
    }
}
