using DAV.Domain.Common;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class PaymentOrderDto : AuditableDto
    {
        public int PaymentOrderId { get; set; }
        public required string PaymentReference { get; set; }
        public bool IsPaid { get; set; }
		public string? ReceivedBy { get; set; }
		public string? Remark { get; set; }
		public DateTime? ReceivedOn { get; set; }
		public int PaymentOrderTypeId { get; set; }
		public string? PaymentOrderTypeDescription { get; set; }
		public string? PaymentOrderTypeLocalDescription { get; set; }
        public decimal Amount { get; set; }
		public PaymentCategory PaymentCategory { get; set; }
        public int SourceId { get; set; }
        public PaymentSubCategory PaymentSubCategory { get; set; }        
        public int SubSourceId { get; set; }
        public DateTime? Date { get; set; }

        public DateTime? ApplicableDateFrom { get; set; }
        public DateTime? ApplicableDateTo { get; set; }

        public ICollection<PaymentOrderDetailDto> PaymentOrderDetails { get; set; } = new List<PaymentOrderDetailDto>();
	}
}
