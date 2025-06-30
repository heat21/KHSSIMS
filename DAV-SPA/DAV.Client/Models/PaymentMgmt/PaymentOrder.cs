using DAV.Client.Models.Common;
using DAV.Client.Models.Settings;
using System.ComponentModel.DataAnnotations;

namespace DAV.Client.Models.PaymentMgmt
{
    public class PaymentOrder : Auditable
    {
        public int PaymentOrderId { get; set; }

        [Range(minimum: 0f, maximum: int.MaxValue, MinimumIsExclusive = true, ErrorMessage = "Amount should be greater than 0")]
        [Display(Name = "Amount")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Reference")]
        public required string PaymentReference { get; set; }

        public bool IsPaid { get; set; }
        public string? ReceivedBy { get; set; }
        public string? Remark { get; set; }
        public DateTime? ReceivedOn { get; set; }
        [Required]
        [Display(Name = "Payment Type")]
        public int PaymentOrderTypeId { get; set; }

        public int SourceId { get; set; }
        public PaymentCategory PaymentCategory { get; set; }
        public PaymentSubCategory? PaymentSubCategory { get; set; }
        public int SubSourceId { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Date { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? ApplicableDateFrom { get; set; }
        
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? ApplicableDateTo { get; set; }

        public ICollection<PaymentOrderDetail> PaymentOrderDetails { get; set; } = new List<PaymentOrderDetail>();

        //public string GetCssClass() => IsPaid ? "bg-green-subtle" : string.Empty;

		public string? PaymentOrderTypeDescription { get; set; }
		public string? PaymentOrderTypeLocalDescription { get; set; }
	}
}
