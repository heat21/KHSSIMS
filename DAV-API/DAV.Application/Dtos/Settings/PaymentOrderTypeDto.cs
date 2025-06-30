using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
    public class PaymentOrderTypeDto
    {
        public int PaymentOrderTypeId { get; set; }
        public PaymentCategory PaymentCategory { get; set; }
        public PaymentSubCategory PaymentSubCategory { get; set; }
        public required string Code { get; set; }
        public string? Description { get; set; }
        public string? LocalLanguageDescription { get; set; }
        public bool? IsActive { get; set; }
        public decimal Amount { get; set; }
        public bool HasReference { get; set; }

    }
}
