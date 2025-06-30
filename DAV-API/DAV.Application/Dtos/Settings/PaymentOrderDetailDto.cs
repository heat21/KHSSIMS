using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
	public class PaymentOrderDetailDto
	{
		public int PaymentOrderDetailId { get; set; }
		public int PaymentOrderTypeId { get; set; }
		public string? PaymentOrderTypeDescription { get; set; }
		public string? PaymentOrderTypeLocalDescription { get; set; }
		public decimal Amount { get; set; }
		public int PaymentOrderId { get; set; }
	}
}
