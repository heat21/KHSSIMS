using DAV.Domain.Common;
namespace DAV.Domain.Models.Settings
{
	public class PaymentOrderType : Auditable
	{
		public int PaymentOrderTypeId { get; set; }
		public PaymentCategory PaymentCategory { get; set; }
		public PaymentSubCategory PaymentSubCategory { get; set; }
		public required string Code { get; set; }
		public string? Description { get; set; }
		public string? LocalLanguageDescription { get; set; }
		public bool? IsActive { get; set; }
        public decimal Amount { get; set; }
		public virtual ICollection<PaymentOrder> PaymentOrders { get; set; } = default!;
	}
}
