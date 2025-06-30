using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.Settings;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS
{
    public class TrainingCenterDto:AuditableDto
	{
		public int TrainingCenterId { get; set; }
		public required string TradeName { get; set; }
		public string? BrandName { get; set; }
		public int TinNo { get; set; }
		public required string ContactPerson { get; set; }
		public required string EmailAddress { get; set; }
		public string? Website { get; set; }
		public string? KebeleName { get; set; }

		public int RegionId { get; set; }

		public int ZoneId { get; set; }

		public int WeredaId { get; set; }

		public int KebeleId { get; set; }


	}

}