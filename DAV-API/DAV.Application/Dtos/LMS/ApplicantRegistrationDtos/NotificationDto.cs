using DAV.Domain.Models.LMS.ApplicantRegistration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAV.Application.Dtos.LMS.ApplicantRegistrationDtos
{
	public class NotificationDto:AuditableDto
	{


		public int NotificationId { get; set; }

		public required NotificationType NotificationType { get; set; }// enum
		public required string NotificationTitle { get; set; }

		public required string NotificationContent { get; set; }

		public required NotificationGatway NotificationGatway { get; set; }// enum
		public required NotificationStatus NotificationStatus { get; set; }// enum
		public int ApplicantId { get; set; }

	}
   
}



