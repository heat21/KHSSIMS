using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Domain.ReadModel
{
	public class PaymentOrderDetailReadModel
	{
		public int PaymentOrderDetailId { get; set; }
		public int PaymentOrderTypeId { get; set; }
		public string PaymentOrderTypeDescription { get; set; } = string.Empty;
		public decimal Amount { get; set; }
	}
}
