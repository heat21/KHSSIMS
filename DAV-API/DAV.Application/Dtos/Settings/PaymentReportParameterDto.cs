using DAV.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.Settings
{
	public class PaymentReportParameterDto
	{
		public DateTime Start { get; set; }
		public DateTime End { get; set; }
        public PaymentReportPaymentStatusType Status { get; set; }
        public PaymentCategory Category { get; set; }
        public int PaymentOrderTypeId { get; set; }

    }
    public enum PaymentReportPaymentStatusType
    {
        Paid,
        Waiting,
        All
    }
    //public enum PaymentReportPaymentCategory
    //{
    //    Vehicle,
    //    Driver,
    //    License,
    //    All
    //}
}
