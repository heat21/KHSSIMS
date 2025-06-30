using DAV.Domain.Common;
using DAV.Domain.Models.VMS;
using System.ComponentModel.DataAnnotations;

namespace DAV.Domain.Models.Settings
{
	public class PaymentOrder : Auditable
    {
        public int PaymentOrderId { get; set; }
		public PaymentCategory PaymentCategory { get; set; }
        public PaymentSubCategory PaymentSubCategory { get; set; }
        /// <summary>
        /// reference to vehicle registration id, applicant id or license id depending on the PaymentCategory field 
        /// </summary>
        public int SourceId { get; set; }
        /// <summary>
        /// reference to vehicle registration id, inspection id, annual inspection id ..., applicant id,  license id depending on the PaymentSubCategory field 
        /// </summary>
        public int SubSourceId { get; set; }
		public DateTime? Date { get; set; }
		public decimal Amount { get; set; }
        public required string PaymentReference { get; set; }
        public bool IsPaid { get; set; }
        public string? ReceivedBy { get; set; }
		public string? Remark { get; set; }
		public DateTime? ReceivedOn { get; set; }

        public DateTime? ApplicableDateFrom { get; set; }
        public DateTime? ApplicableDateTo { get; set; }

        public int PaymentOrderTypeId { get; set; }
        public virtual PaymentOrderType PaymentOrderType { get; set; } = default!;
        
        public virtual ICollection<PaymentOrderDetail> PaymentOrderDetails { get; set; } = default!;
    }
}
    

