using DAV.Client.Models.Common;
using System.ComponentModel.DataAnnotations;
using System.Security.AccessControl;

namespace DAV.Client.Models.Settings
{
	public class PaymentOrderType
	{
		public int PaymentOrderTypeId { get; set; }

		[Required]
		[Display(Name ="Payment Category")]
		public PaymentCategory? PaymentCategory { get; set; }
		public string Code { get; set; } = string.Empty;
        [Required]
        public PaymentSubCategory? PaymentSubCategory { get; set; }
        [Required]
		public string? Description { get; set; }

		[Required]
		[Display(Name ="Local Description")]
		public string? LocalLanguageDescription { get; set; }

		public bool? IsActive { get; set; }
        public decimal Amount { get; set; }
        public bool HasReference { get; set; }
    }
	
}


