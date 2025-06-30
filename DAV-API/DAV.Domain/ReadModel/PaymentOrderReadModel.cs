using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.ReadModel
{
	public class PaymentOrderReadModel 
	{
		public int PaymentOrderId { get; set; }
		public required string PaymentReference { get; set; }
		public string? CreatedBy { get; set; } = string.Empty;
		public string? ModifiedBy { get; set; }
		public DateTime CreatedDate { get; set; } = DateTime.Now;
		public DateTime? ModifiedDate { get; set; }
		public bool IsPaid { get; set; }
		public string? ReceivedBy { get; set; }
		public DateTime? ReceivedOn { get; set; }
		public int PaymentOrderTypeId { get; set; }
		public string PaymentOrderTypeDescription { get; set; } = string.Empty;
		public int SourceId { get; set; }
		public decimal Amount { get; set; }
		public PaymentCategory PaymentCategory { get; set; }
		public PaymentSubCategory PaymentSubCategory { get; set; }
		public DateTime? Date { get; set; }

        public DateTime? ApplicableDateFrom { get; set; }
        public DateTime? ApplicableDateTo { get; set; }

        public string? Remark { get; set; }
        public ICollection<PaymentOrderDetailReadModel> PaymentOrderDetails { get; set; } = new List<PaymentOrderDetailReadModel>();
	}
}
