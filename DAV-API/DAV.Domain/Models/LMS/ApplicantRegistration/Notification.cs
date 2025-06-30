using DAV.Domain.Common;
using DAV.Domain.Models.LMS;

namespace DAV.Domain.Models.LMS.ApplicantRegistration
{
    public class Notification : Auditable
    {

        public int NotificationId { get; set; }

        public required NotificationType NotificationType { get; set; }// enum
        public required string NotificationTitle { get; set; }

        public required string NotificationContent { get; set; }

        public  required NotificationGatway NotificationGatway { get; set; }// enum
        public required NotificationStatus NotificationStatus { get; set; }// enum
        public int ApplicantId { get; set; }
        public virtual required Applicant Applicant { get; set; }

    }



    public enum NotificationType
    {
        ExamSchedule,
        ExamResult,
        LicenseAcceptance


    }

    public enum NotificationGatway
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
