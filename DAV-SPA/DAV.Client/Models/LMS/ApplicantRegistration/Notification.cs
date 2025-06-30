namespace DAV.Client.Models.LMS.ApplicantRegistration
{
	public class Notification
	{
		public int NotificationId { get; set; }
		public required NotificationType NotificationType { get; set; } = 0;
		public required string NotificationTitle { get; set; }
		public required string NotificationContent { get; set; }
		public required NotificationGateway NotificationGatway { get; set; } = 0;// enum
		public required NotificationStatus NotificationStatus { get; set; } = 0;// enum
		public int ApplicantId { get; set; }
	}
	public enum NotificationType
	{
		ExamSchedule,
		ExamResult,
		LicenseAcceptance


	}

	public enum NotificationGateway
	{
		Sms,
		Email,
		Call,
		Website,


	}
	public enum NotificationStatus
	{
		Success,
		failure,
	}
}
