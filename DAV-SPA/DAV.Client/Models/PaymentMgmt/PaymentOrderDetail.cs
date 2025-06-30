namespace DAV.Client.Models.PaymentMgmt
{
    public class PaymentOrderDetail
    {
        public int PaymentOrderDetailId { get; set; }
        public int PaymentOrderTypeId { get; set; }
        public decimal Amount { get; set; }
        public int PaymentOrderId { get; set; }

		public string? PaymentOrderTypeDescription { get; set; }
		public string? PaymentOrderTypeLocalDescription { get; set; }
	}
}
