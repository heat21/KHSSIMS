using DAV.Client.Models.LMS.Examination;
using DAV.Domain.Models.LMS;
using DAV.Domain.Models.LMS.ApplicantRegistration;
using DAV.Domain.Models.LMS.DrivingLicense;
using DAV.Domain.Models.LMS.Examination;
using DAV.Domain.Models.LMS.Examination.Schedule;
using DAV.Domain.Models.TMS;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;



namespace YourNamespace.EntityConfigurations
{
    //Applicant
    public class ApplicantConfiguration : IEntityTypeConfiguration<Applicant>
	{
		public void Configure(EntityTypeBuilder<Applicant> builder)
		{
			// Configure properties
			builder.Property(p => p.FirstName).IsRequired().HasMaxLength(100);
			builder.Property(p => p.FirstNameEnglish).IsRequired().HasMaxLength(100);
			builder.Property(p => p.MiddleName).IsRequired().HasMaxLength(100);
			builder.Property(p => p.MiddleNameEnglish).IsRequired().HasMaxLength(100);
			builder.Property(p => p.LastName).IsRequired().HasMaxLength(100);
			builder.Property(p => p.LastNameEnglish).IsRequired().HasMaxLength(100);
			builder.Property(p => p.Gender).IsRequired().HasMaxLength(100);
			builder.Property(p => p.BirthDate).IsRequired().HasMaxLength(100);
			builder.Property(p => p.PhoneNumber).IsRequired().HasMaxLength(100);
			builder.Property(p => p.Email).IsRequired().HasMaxLength(100);
			//builder.Property(p => p.ProfilePicture).IsRequired().HasMaxLength(100);

			//builder.Property(p => p.Region).IsRequired().HasMaxLength(100);
			//builder.Property(p => p.Zone).IsRequired().HasMaxLength(100);
			//builder.Property(p => p.Wereda).IsRequired().HasMaxLength(100);
		    builder.Property(p => p.Approval).IsRequired().HasMaxLength(100);
			builder.Property(p => p.TheoreticalExam).IsRequired().HasMaxLength(100);
			builder.Property(p => p.PracticalExam).IsRequired().HasMaxLength(100);
			builder.Property(p => p.BirthPlace).IsRequired().HasMaxLength(100);
			builder.Property(p => p.KebeleName).HasMaxLength(100);
			builder.Property(p => p.Blood).HasMaxLength(100);
			builder.Property(p => p.ApplicantPhoto).HasMaxLength(100);
			builder.Property(p => p.OldApplicantId).HasMaxLength(100);
			builder.Property(p => p.Year).HasMaxLength(100);
			builder.Property(p => p.Month).HasMaxLength(100);
			builder.Property(p => p.Date).HasMaxLength(100);
			builder.Property(p => p.HealthCheckUp).HasMaxLength(100);
			builder.Property(p => p.TriningTimeFrom).HasMaxLength(100);
			builder.Property(p => p.TriningTimefromDay).HasMaxLength(100);
			builder.Property(p => p.TriningTimefromMonth).HasMaxLength(100);
			builder.Property(p => p.TriningTimefromYear).HasMaxLength(100);
			builder.Property(p => p.TriningTimeUpTo).HasMaxLength(100);
			builder.Property(p => p.TriningTimeUpToDay).HasMaxLength(100);
			builder.Property(p => p.TriningTimeUpToMonth).HasMaxLength(100);
			builder.Property(p => p.TriningTimefromMonth).HasMaxLength(100);
			builder.Property(p => p.RegistrationDay).HasMaxLength(100);      //
			builder.Property(p => p.RegistrationMonth).HasMaxLength(100);      //
			builder.Property(p => p.RegistrationYear).HasMaxLength(100);      //    public int? RegistrationDay { get; set; }
            builder.Property(p => p.TriningTimeUpToYear).HasMaxLength(100);      //
			builder.Property(p => p.TriningTimeUpToYear).HasMaxLength(100);      //
        //builder.HasOne(p => p.TrainingCenter).WithMany().HasForeignKey(p => p.TrainingCenterId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        //builder.HasOne(p => p.LicenseLevel).WithMany().HasForeignKey(p => p.LicenseLevelId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        //builder.HasOne(p => p.Region).WithMany().HasForeignKey(p => p.RegionId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        //builder.HasOne(p => p.Zone)
        //		.WithMany().HasForeignKey(vr => vr.ZoneId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        //builder.HasOne(vr => vr.Wereda).WithMany().HasForeignKey(vr => vr.WeredaId).IsRequired()
        //	.OnDelete(DeleteBehavior.Restrict);

        //builder.HasOne(p => p.Kebele).WithMany().HasForeignKey(p => p.KebeleId).IsRequired().OnDelete(DeleteBehavior.Restrict);

        builder.ToTable("Applicant");

		}
	}
	public class ApplicantDocumentConfiguration : IEntityTypeConfiguration<ApplicantDocument>
	{
		public void Configure(EntityTypeBuilder<ApplicantDocument> builder)
		{
			// Configure properties
			;
			builder.Property(a => a.FilePath);
			builder.Property(a => a.FileName);
			builder.Property(a => a.FileSize);
			builder.Property(a => a.ContentType);
		}
	}
    public  class ApplicantAdditionalLicenseConfiguration : IEntityTypeConfiguration<ApplicantAdditionalLicense>
    {
        public void Configure(EntityTypeBuilder<ApplicantAdditionalLicense> builder)
        {
            // Configure properties
            ;
            builder.Property(a => a.ApplicantAdditionalLicenseId);
            builder.Property(a => a.LicenseTypeId);
			builder.Property(a => a.ApplicantId);
           
        }
    }
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
	{
		public void Configure(EntityTypeBuilder<Notification> builder)
		{
			// Configure properties
			builder.Property(n => n.NotificationType).IsRequired().HasMaxLength(50);
			builder.Property(n => n.NotificationTitle).IsRequired().HasMaxLength(50);
			builder.Property(n => n.NotificationContent).IsRequired().HasMaxLength(50);
			builder.Property(n => n.NotificationGatway).IsRequired().HasMaxLength(50);
			builder.Property(n => n.NotificationStatus).IsRequired().HasMaxLength(50);
			//
		//	builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			builder.ToTable("Notification");
		}


	}

	public class LicenseConfiguration : IEntityTypeConfiguration<License>
	{
		public void Configure(EntityTypeBuilder<License> builder)
		{
			//Configure properties
			builder.Property(l => l.FirstName).IsRequired().HasMaxLength(50);
			builder.Property(l => l.FirstNameEnglish).IsRequired().HasMaxLength(50);
			builder.Property(l => l.MiddleName).IsRequired().HasMaxLength(50);
			builder.Property(l => l.MiddleNameEnglish).IsRequired().HasMaxLength(50);
			builder.Property(l => l.LastName).IsRequired().HasMaxLength(50);
			builder.Property(l => l.LastNameEnglish).IsRequired().HasMaxLength(50);
			builder.Property(l => l.LicenseNumber).IsRequired().HasMaxLength(50);
			builder.Property(l => l.KebeleName).HasMaxLength(50);
			builder.Property(l => l.BirthDay).HasMaxLength(50);
			builder.Property(l => l.BirthMonth).HasMaxLength(50);
			builder.Property(l => l.BirthYear).HasMaxLength(50);
			builder.Property(l => l.IssueDay).HasMaxLength(50);
			builder.Property(l => l.IssueMonth).HasMaxLength(50);
			builder.Property(l => l.IssueYear).HasMaxLength(50);
			builder.Property(l => l.ExpirationDay).HasMaxLength(50);
			builder.Property(l => l.ExpirationMonth).HasMaxLength(50);
			builder.Property(l => l.ExpirationYear).HasMaxLength(50);
			builder.Property(l => l.TransferedDate).HasMaxLength(50);
			builder.Property(l => l.RegistrationType).HasMaxLength(50);
			builder.Property(l => l.Blood).HasMaxLength(50);
		
			//builder.Property(l => l.TransferedDay).HasMaxLength(50);
			//builder.Property(l => l.TransferedMonth).HasMaxLength(50);
			//builder.Property(l => l.TransferedYear).HasMaxLength(50);
			builder.Property(l => l.TransferedsDay).HasMaxLength(50);
			builder.Property(l => l.TransferedsMonth).HasMaxLength(50);
			builder.Property(l => l.TransferedsYear).HasMaxLength(50);
			builder.Property(l => l.TransferedReason).HasMaxLength(50);
			builder.Property(l => l.IsActive).HasMaxLength(50);
			builder.Property(l => l.IsTransfered).HasMaxLength(50);
			builder.Property(l => l.TheoreticalResult).HasMaxLength(50);
			builder.Property(l => l.PracticalResult).HasMaxLength(50);
			builder.Property(l => l.PaymentAmount).HasMaxLength(50);
			builder.Property(l => l.TrainingCenter).HasMaxLength(50);
			builder.Property(l => l.OldLicenseNumber).HasMaxLength(50);
			builder.Property(l => l.PaymentDate).HasMaxLength(50);
			builder.Property(l => l.ThoreticalExamDate).HasMaxLength(50);
			builder.Property(l => l.PracticalExamDate).HasMaxLength(50);
			builder.Property(l => l.PaymentDay).HasMaxLength(50);
			builder.Property(l => l.PaymentMonth).HasMaxLength(50);
			builder.Property(l => l.PaymentYear).HasMaxLength(50);
			builder.Property(l => l.ThoreticalExamDay).HasMaxLength(50);
			builder.Property(l => l.ThoreticalExamMonth).HasMaxLength(50);
			builder.Property(l => l.ThoreticalExamYear).HasMaxLength(50);
			builder.Property(l => l.PracticalExamDay).HasMaxLength(50);
			builder.Property(l => l.PracticalExamMonth).HasMaxLength(50);
			builder.Property(l => l.PracticalExamYear).HasMaxLength(50);
			builder.Property(l => l.LastGivenDate).HasMaxLength(50);
			builder.Property(l => l.LastGivenDay).HasMaxLength(50);
			builder.Property(l => l.LastGivenMonth).HasMaxLength(50);
			builder.Property(l => l.LastGivenYear).HasMaxLength(50);
			builder.Property(l => l.LastRenewalDate).HasMaxLength(50);
			builder.Property(l => l.LastRenewalDay).HasMaxLength(50);
			builder.Property(l => l.LastRenewalMonth).HasMaxLength(50);
			builder.Property(l => l.LastRenewalYear).HasMaxLength(50);
          builder.ToTable("License");

		}

	}
	public class LicenseDocumentAttachmentConfiguration : IEntityTypeConfiguration<LicenseDocumentAttachment>
	{
		public void Configure(EntityTypeBuilder<LicenseDocumentAttachment> builder)
		{
			// Configure properties
			;
			//builder.Property(a => a.FilePath);
			builder.Property(a => a.FileName);
			builder.Property(a => a.FileSize);
			builder.Property(a => a.ContentType);
		}
	}
	public class LicenseLevelConfiguration : IEntityTypeConfiguration<LicenseLevel>
	{
		public void Configure(EntityTypeBuilder<LicenseLevel> builder)
		{
			// Configure properties
			builder.Property(l => l.Name).IsRequired().HasMaxLength(50);
			builder.Property(l => l.Description).IsRequired().HasMaxLength(50);


		}

	}	public class LicenseInjunctionConfiguration : IEntityTypeConfiguration<LicenseInjunction>
	{
		public void Configure(EntityTypeBuilder<LicenseInjunction> builder)
		{
			// Configure properties
			builder.Property(l => l.LicenseInjunctionId).IsRequired().HasMaxLength(50);
			builder.Property(l => l.InjunctionStatus).HasMaxLength(50);
			builder.Property(l => l.InjunctionDate).HasMaxLength(50);
			builder.Property(l => l.InjunctionLetterReceptionDate).HasMaxLength(50);
			builder.Property(l => l.InjunctionReferenceNumber).HasMaxLength(50);
			builder.Property(l => l.InjunctionLetterNumber).HasMaxLength(50);
			builder.Property(l => l.IsInjunctionApproved).HasMaxLength(50);
			builder.Property(l => l.InjunctionApprovedBy).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftedDate).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftedReceivedDate).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftedReferenceNumber).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftedReceivedBy).HasMaxLength(50);
			builder.Property(l => l.InjunctionDuration).HasMaxLength(50);
			builder.Property(l => l.InjunctionRemark).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftingRemark).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftedApprovedBy).HasMaxLength(50);
			builder.Property(l => l.IsInjunctionLiftedApproved).HasMaxLength(50);
			builder.Property(l => l.Appendix).HasMaxLength(50);
			//builder.Property(l => l.ServiceNumber).HasMaxLength(50);
			builder.Property(l => l.practicalExamScore).HasMaxLength(50);
			builder.Property(l => l.practicalExamDate).HasMaxLength(50);
			builder.Property(l => l.PracticalExamDay).HasMaxLength(50);
			builder.Property(l => l.PracticalExamMonth).HasMaxLength(50);
			builder.Property(l => l.PracticalExamYear).HasMaxLength(50);
			builder.Property(l => l.InjunctionMonth).HasMaxLength(50);
			builder.Property(l => l.InjunctionYear).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftedDay).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftedMonth).HasMaxLength(50);
			builder.Property(l => l.InjunctionLiftedYear).HasMaxLength(50);
			builder.Property(l => l.InjunctionLetterReceptionDay).HasMaxLength(50);
			builder.Property(l => l.InjunctionLetterReceptionMonth).HasMaxLength(50);
			builder.Property(l => l.InjunctionLetterReceptionYear).HasMaxLength(50);


		}

	}
	public class LicenseTypeConfiguration : IEntityTypeConfiguration<LicenseType>
	{
		public void Configure(EntityTypeBuilder<LicenseType> builder)
		{
			// Configure properties
			builder.Property(l => l.Name).IsRequired().HasMaxLength(50);
			builder.Property(l => l.MinAge).IsRequired().HasMaxLength(50);
			builder.Property(l => l.PreRequest).IsRequired().HasMaxLength(50);
			builder.Property(l => l.Years).IsRequired().HasMaxLength(50);



		}

	}
	public class InjunctionTypeConfiguration : IEntityTypeConfiguration<InjunctionType>
	{
		public void Configure(EntityTypeBuilder<InjunctionType> builder)
		{
			// Configure properties
			builder.Property(l => l.Name).IsRequired().HasMaxLength(50);
          }

	}
    public class AdditionalLicenseConfiguration : IEntityTypeConfiguration<AdditionalLicense>
    {
        public void Configure(EntityTypeBuilder<AdditionalLicense> builder)
        {
            // Configure properties
            builder.Property(l => l.AdditionalLicenseId).HasMaxLength(50);
   //         builder.Property(l => l.IssueDate).HasMaxLength(50);
   //         builder.Property(l => l.IssueDay).HasMaxLength(50);
   //         builder.Property(l => l.IssueMonth).HasMaxLength(50);
   //         builder.Property(l => l.IssueYear).HasMaxLength(50);  
			//builder.Property(l => l.ExpirationDate).HasMaxLength(50);
   //         builder.Property(l => l.ExpirationDay).HasMaxLength(50);
   //         builder.Property(l => l.ExpirationMonth).HasMaxLength(50);
   //         builder.Property(l => l.ExpirationYear).HasMaxLength(50);



        }

    }

public class LicenseRenewalConfiguration : IEntityTypeConfiguration<LicenseRenewal>
    {
        public void Configure(EntityTypeBuilder<LicenseRenewal> builder)
        {
            // Configure properties
            builder.Property(l => l.LicenseRenewalId).IsRequired(); // Primary Key
            builder.Property(l => l.RenewalDay).HasMaxLength(50);
            builder.Property(l => l.RenewalMonth).HasMaxLength(50);
            builder.Property(l => l.RenewalYear).HasMaxLength(50);
            builder.Property(l => l.RenewalFromDay).HasMaxLength(50);
            builder.Property(l => l.RenewalFromMonth).HasMaxLength(50);
            builder.Property(l => l.RenewalFromYear).HasMaxLength(50);
            builder.Property(l => l.RenewalUpToMonth).HasMaxLength(50);
            builder.Property(l => l.RenewalUpToYear).HasMaxLength(50);
            builder.Property(l => l.Reason).HasMaxLength(50);
            builder.Property(l => l.LetterNumber).HasMaxLength(50);
            builder.Property(l => l.CardSerialNumber).HasMaxLength(50);
            builder.Property(l => l.Remark).HasMaxLength(50);
            builder.Property(l => l.LetterDay).HasMaxLength(50);
            builder.Property(l => l.LetterMonth).HasMaxLength(50);
            builder.Property(l => l.LetterYear).HasMaxLength(50);
            //builder.Property(l => l.ForeignLicenseNumber).HasMaxLength(50);
            builder.Property(l => l.InvoiceNumber).HasMaxLength(50);
            builder.Property(l => l.PoliceLetterNumber).HasMaxLength(50);
            builder.Property(l => l.PoliceLetterDay).HasMaxLength(50);
            builder.Property(l => l.PoliceLetterMonth).HasMaxLength(50);
            builder.Property(l => l.PoliceLetterYear).HasMaxLength(50);
            builder.Property(l => l.IsRenewalApproved).HasMaxLength(50);
            builder.Property(l => l.InsertedBy).HasMaxLength(50);

            // Configure relationships
            //builder.HasOne(lr => lr.License)
            //    .WithMany(l => l.LicenseRenewals)
            //    .HasForeignKey(lr => lr.LicenseId)
            //    .OnDelete(DeleteBehavior.Cascade); // Optional, depending on your needs

            //builder.HasOne(lr => lr.Applicant)
            //    .WithMany() // No collection in Applicant to avoid cyclic reference
            //    .HasForeignKey(lr => lr.ApplicantId) // Foreign key for Applicant
            //    .OnDelete(DeleteBehavior.SetNull); // Optional
        }
    }

    public class ExamConfiguration : IEntityTypeConfiguration<Exam>
	{
		public void Configure(EntityTypeBuilder<Exam> builder)
		{
			// Configure properties
			builder.Property(e => e.Step).IsRequired().HasMaxLength(50);
			//builder.Property(e => e.ExamType).IsRequired().HasMaxLength(50);
			//builder.Property(e => e.ExamPlace).IsRequired().HasMaxLength(50);
			builder.Property(e => e.ExamDate).IsRequired().HasMaxLength(50);
			builder.Property(e => e.Score).IsRequired().HasMaxLength(50);
			//builder.Property(e => e.Language).IsRequired().HasMaxLength(50);
			builder.Property(e => e.ExamStartingTime).HasMaxLength(50);
			builder.Property(e => e.ExamEndingTime).HasMaxLength(50);
			builder.Property(e => e.ExamDuration).IsRequired().HasMaxLength(50);
			builder.Property(e => e.ExamStatus);
			builder.Property(e => e.ThoeryExamType);
            // builder.Property(p => p.CreatedAt) ;

            //Relationship  
            //builder.HasOne(p => p.ExamSchedule).WithMany().HasForeignKey(p => p.ExamScheduleId)
            //builder.HasOne(p => p.ApplicantExamSchedule).WithMany().HasForeignKey(p => p.ApplicantExamScheduleId)
            builder.ToTable("Exam");
		}



	}
	public class ExamDetailConfiguration : IEntityTypeConfiguration<ExamDetail>
	{
		public void Configure(EntityTypeBuilder<ExamDetail> builder)
		{
			// Configure properties

			builder.Property(e => e.UserAnswer).HasMaxLength(50);

			builder.Property(e => e.CorrectAnswer).IsRequired().HasMaxLength(50);
			// builder.Property(p => p.CreatedAt) ;

			//builder.HasOne(p => p.Exam).WithMany(p=>p.ExamDetails).HasForeignKey(p => p.ExamId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			//builder.HasOne(p => p.Question).WithMany(p=>p.ExamDetails).HasForeignKey(p => p.QuestionId).IsRequired().OnDelete(DeleteBehavior.Restrict);
			builder.ToTable("ExamDetail");
		}



	}

}
public class PracticalExamConfiguration : IEntityTypeConfiguration<PracticalExam>
{
    public void Configure(EntityTypeBuilder<PracticalExam> builder)
    {
        // Configure properties

        builder.Property(e => e.PracticalExamId).HasMaxLength(50);

        builder.Property(e => e.Score).IsRequired().HasMaxLength(50);
        builder.Property(e => e.ExamDate).IsRequired().HasMaxLength(50);
        builder.Property(e => e.ExamDay).HasMaxLength(50);
        builder.Property(e => e.ExamMonth).HasMaxLength(50);
        builder.Property(e => e.ExamYear).HasMaxLength(50);
        builder.Property(e => e.VerficationDay).HasMaxLength(50);
        builder.Property(e => e.VerficationYear).HasMaxLength(50);
        builder.Property(e => e.VerficationMonth).HasMaxLength(50);
        builder.Property(e => e.VerficationDay).HasMaxLength(50);
        builder.Property(e => e.NumberFails).HasMaxLength(50);
        //builder.Property(e => e.ExamPlace).HasMaxLength(50);
        builder.Property(e => e.VerifiedBy).HasMaxLength(50);
        builder.Property(e => e.VerificatinDate).HasMaxLength(50);
        builder.Property(e => e.ExamStatus).HasMaxLength(50);
      ;
        // builder.Property(p => p.CreatedAt) ;

        //builder.HasOne(p => p.Exam).WithMany(p=>p.ExamDetails).HasForeignKey(p => p.ExamId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        //builder.HasOne(p => p.Question).WithMany(p=>p.ExamDetails).HasForeignKey(p => p.QuestionId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        builder.ToTable("PracticalExam");
    }



}

public class ExamPlaceConfiguration : IEntityTypeConfiguration<ExamPlace>
{
    public void Configure(EntityTypeBuilder<ExamPlace> builder)
    {
        // Configure properties

        builder.Property(e => e.ExamPlaceId).HasMaxLength(50);

        builder.Property(e => e.Place).IsRequired().HasMaxLength(50);
  
        ;
        // builder.Property(p => p.CreatedAt) ;

        //builder.HasOne(p => p.Exam).WithMany(p=>p.ExamDetails).HasForeignKey(p => p.ExamId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        //builder.HasOne(p => p.Question).WithMany(p=>p.ExamDetails).HasForeignKey(p => p.QuestionId).IsRequired().OnDelete(DeleteBehavior.Restrict);
        builder.ToTable("ExamPlace");
    }



}

public class ExamCategoryConfiguration : IEntityTypeConfiguration<QuestionCategory>
{
	public void Configure(EntityTypeBuilder<QuestionCategory> builder)
	{
		// Configure properties

		builder.Property(e => e.Name).IsRequired().HasMaxLength(50);


		// builder.Property(p => p.CreatedAt) ;



	}

}
public class ExamCodeConfiguration : IEntityTypeConfiguration<ExamCode>
{
	public void Configure(EntityTypeBuilder<ExamCode> builder)
	{
		// Configure properties

		builder.Property(e => e.Code1).IsRequired().HasMaxLength(50);
		builder.Property(e => e.Code2).IsRequired().HasMaxLength(50);
		builder.Property(e => e.IsExpired).IsRequired();
		builder.Property(e => e.IsExpired).IsRequired();


		// builder.Property(p => p.CreatedAt) ;



	}

}
public class ExamSettingConfiguration : IEntityTypeConfiguration<ExamSetting>
{
	public void Configure(EntityTypeBuilder<ExamSetting> builder)
	{
		// Configure properties

		builder.Property(e => e.PassMark).IsRequired().HasMaxLength(50);
		builder.Property(e => e.NumberOfQuestion).IsRequired().HasMaxLength(50);
		builder.Property(e => e.TimeDurationInMinute).IsRequired().HasMaxLength(50);

		////relationShip.....
		//builder.HasOne(p => p.LicenseLevel).WithMany().HasForeignKey(p => p.LicenseLevelId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		//builder.ToTable("ExamSetting");
		//// builder.Property(p => p.CreatedAt) ;



	}

}
public class ExamSettingCategoryConfiguration : IEntityTypeConfiguration<ExamSettingCategory>
{
	public void Configure(EntityTypeBuilder<ExamSettingCategory> builder)
	{
		// Configure properties

		builder.Property(e => e.NumberOfQuestion).IsRequired().HasMaxLength(50);

		//relation ship   
		//builder.HasOne(p => p.QuestionCategory).WithMany().HasForeignKey(p => p.QuestionCategoryId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		//builder.HasOne(p => p.ExamSetting).WithMany().HasForeignKey(p => p.ExamSettingId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		builder.ToTable("ExamCatogrySetting");



		// builder.Property(p => p.CreatedAt) ;



	}

}
//
public class ExamScheduleConfiguration : IEntityTypeConfiguration<ExamSchedule>
{
	public void Configure(EntityTypeBuilder<ExamSchedule> builder)
	{
		// Configure properties
		builder.Property(e => e.ExamDate).IsRequired();
		builder.Property(e => e.StartTime).IsRequired();
		builder.Property(e => e.EndTime).IsRequired();
		builder.Property(e => e.ExamDay).IsRequired();
		builder.Property(e => e.ExamMonth).IsRequired();
		builder.Property(e => e.ExamYear).IsRequired();
		builder.Property(e => e.ExaminerTwoId).IsRequired();

    //builder.Property(e => e.ExamPlace).IsRequired();


}
}
public class ApplicantExamScheduleConfiguration : IEntityTypeConfiguration<ApplicantExamSchedule>
{
    public void Configure(EntityTypeBuilder<ApplicantExamSchedule> builder)
    {
		// Configure properties
		builder.Property(e => e.Status);
		builder.Property(e => e.FullName);
        //builder.HasOne(p => p.ExamSchedule).WithMany().HasForeignKey(p => p.ExamScheduleId).IsRequired();
        //builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired();

    }
}
public class ExamShiftConfiguration : IEntityTypeConfiguration<ExamShift>
{
    public void Configure(EntityTypeBuilder<ExamShift> builder)
    {
        // Configure properties
        builder.Property(e => e.StartTime);
        builder.Property(e => e.EndTime);
        builder.Property(e => e.Name);
        //builder.HasOne(p => p.ExamSchedule).WithMany().HasForeignKey(p => p.ExamScheduleId).IsRequired();
        //builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired();

    }
}
public class ExaminerConfiguration : IEntityTypeConfiguration<Examiner>
{
    public void Configure(EntityTypeBuilder<Examiner> builder)
    {
        // Configure properties
        builder.Property(e => e.Name);
        builder.Property(e => e.NameEnglish);
       
        //builder.HasOne(p => p.ExamSchedule).WithMany().HasForeignKey(p => p.ExamScheduleId).IsRequired();
        //builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired();

    }
}
public class ExaminerTwoConfiguration : IEntityTypeConfiguration<ExaminerTwo>
{
    public void Configure(EntityTypeBuilder<ExaminerTwo> builder)
    {
        // Configure properties
        builder.Property(e => e.Name);
        builder.Property(e => e.NameEnglish);
       
        //builder.HasOne(p => p.ExamSchedule).WithMany().HasForeignKey(p => p.ExamScheduleId).IsRequired();
        //builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired();

    }
}
//
public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
	public void Configure(EntityTypeBuilder<Question> builder)
	{
		// Configure properties
		builder.Property(e => e.TextQuestion);
		builder.Property(e => e.QuestionImge);
		builder.Property(e => e.QuestionImageType);
		builder.Property(e => e.Language);
		builder.Property(e => e.IsChoice1Image);
		builder.Property(e => e.Choice1Image);
		builder.Property(e => e.Choice1Text);
		builder.Property(e => e.IsChoice2Image);
		builder.Property(e => e.Choice2Image);
		builder.Property(e => e.Choice2Text);
		builder.Property(e => e.IsChoice3Image);
		builder.Property(e => e.Choice3Image);
		builder.Property(e => e.Choice3Text);
		builder.Property(e => e.IsChoice4Image);
		builder.Property(e => e.Choice4Image);
		builder.Property(e => e.Choice4Text);
		builder.Property(e => e.IsChoice5Image);
		builder.Property(e => e.Choice5Image);
		builder.Property(e => e.Choice5Text);
		builder.Property(e => e.Difficulty);
		builder.Property(e => e.IsCommonToAll);
		builder.Property(e => e.Answer);


        //builder.Property(e => e.Language).IsRequired().HasMaxLength(50) ;
        //relationShip...... Choice
        //builder.HasOne(p => p.QuestionCategory).WithMany().HasForeignKey(p => p.QuestionCategoryId).IsRequired().OnDelete(DeleteBehavior.Restrict);


        builder.ToTable("Question");
	}

}

public class ChoiceConfiguration : IEntityTypeConfiguration<Choice>
{
	public void Configure(EntityTypeBuilder<Choice> builder)
	{
		// Configure properties
		builder.Property(e => e.Text).IsRequired().HasMaxLength(50);
		builder.Property(e => e.IsCorrect).IsRequired().HasMaxLength(50);
		//relationShip......
		//builder.HasOne(p => p.Question).WithMany().HasForeignKey(p => p.QuestionId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		builder.ToTable("Choice");
		//builder.HasOne(vr => vr.Question).WithMany(tc => tc.Choices).HasForeignKey(tc => tc.QuestionId);
	}
}

public class IncidenteConfiguration : IEntityTypeConfiguration<Incident>
{
	public void Configure(EntityTypeBuilder<Incident> builder)
	{
		// Configure properties
		builder.HasKey(i => i.IncidentId);
		builder.Property(i => i.LicenseNumber).IsRequired().HasMaxLength(50);
		builder.Property(i => i.PlateNumber).IsRequired().HasMaxLength(50);
		//builder.Property(i => i.IncidentDocuments).IsRequired();
		//builder.Property(i => i.Description).IsRequired().HasMaxLength(50);
		//builder.Property(i => i.Cause).IsRequired().HasMaxLength(50);
		builder.Property(i => i.ImpactDamage).IsRequired().HasMaxLength(50);
		builder.Property(i => i.DamageAmount).HasMaxLength(50).HasColumnType("decimal(18,2)").IsRequired();
		builder.Property(i => i.ReportedBy).IsRequired().HasMaxLength(50);
		// relationShip.........
		//builder.HasMany(id => id.IncidentDocuments)
		//	.WithOne(tc => tc.Incident)
		//	.HasForeignKey(i => i.IncidentId);

		builder.ToTable("Incident");

	}
}

public class IncidentDocumentConfiguration : IEntityTypeConfiguration<IncidentDocument>
{
	public void Configure(EntityTypeBuilder<IncidentDocument> builder)
	{
		// Configure properties
		builder.Property(a => a.FilePath).IsRequired().HasMaxLength(50);
		builder.Property(a => a.FileName).IsRequired().HasMaxLength(50);
		builder.Property(a => a.FileSize).IsRequired().HasMaxLength(50);
		builder.Property(a => a.ContentType).IsRequired().HasMaxLength(50);
	}
}

//
public class PenaltyConfiguration : IEntityTypeConfiguration<Penalty>
{
	public void Configure(EntityTypeBuilder<Penalty> builder)
	{
		// Configure properties 
		builder.Property(e => e.LicenseNumber).IsRequired().HasMaxLength(50);
		builder.Property(e => e.Violation).IsRequired().HasMaxLength(50);
		builder.Property(i => i.FineAmount).HasMaxLength(50).HasColumnType("decimal(18,2)");
		builder.Property(e => e.IssueDate).IsRequired().HasMaxLength(50);
		builder.Property(e => e.IssuedBy).IsRequired().HasMaxLength(50);
		builder.Property(e => e.Description).IsRequired().HasMaxLength(50);
		// relationship    
		//builder.HasOne(p => p.Incident).WithMany().HasForeignKey(p => p.IncidentId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		builder.ToTable("Penalty");



	}
}
public class WantedDriverConfiguration : IEntityTypeConfiguration<WantedDriver>
{
	public void Configure(EntityTypeBuilder<WantedDriver> builder)
	{
		// Configure properties 
		builder.Property(w => w.LicenseNumber).IsRequired().HasMaxLength(50);
		builder.Property(w => w.WantedStatus).HasMaxLength(50);
		builder.Property(w => w.WantedReason).IsRequired().HasMaxLength(50);
		builder.Property(w => w.Description).IsRequired().HasMaxLength(50);

	}
}
//
public class WantedVehicleConfiguration : IEntityTypeConfiguration<WantedVehicle>
{
	public void Configure(EntityTypeBuilder<WantedVehicle> builder)
	{
		// Configure properties 
		builder.Property(w => w.PlateNumber).IsRequired().HasMaxLength(50);
		builder.Property(w => w.VehicleType).IsRequired().HasMaxLength(50);
		builder.Property(w => w.WantedStatus).IsRequired().HasMaxLength(50);
		builder.Property(w => w.WantedReason).IsRequired().HasMaxLength(50);
		builder.Property(w => w.Description).IsRequired().HasMaxLength(50);

	}
}
//
public class TrainingCenterConfiguration : IEntityTypeConfiguration<TrainingCenter>
{
	public void Configure(EntityTypeBuilder<TrainingCenter> builder)
	{
		// Configure properties 
		builder.Property(w => w.TradeName).IsRequired().HasMaxLength(50);
		builder.Property(w => w.BrandName).IsRequired().HasMaxLength(50);
		builder.Property(w => w.TinNo).IsRequired().HasMaxLength(50);
		builder.Property(w => w.ContactPerson).IsRequired().HasMaxLength(50);
		builder.Property(w => w.EmailAddress).IsRequired().HasMaxLength(50);
		builder.Property(w => w.Website).HasMaxLength(50);
		builder.Property(w => w.KebeleName).HasMaxLength(50);

		//

		////builder.HasMany(vr => vr.Applicants).WithOne(tc => tc.TrainingCenter).HasForeignKey(tc => tc.ApplicantId)
		//// .IsRequired().OnDelete(DeleteBehavior.Cascade);
		//builder.HasOne(p => p.Region).WithMany().HasForeignKey(p => p.RegionId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		//builder.HasOne(p => p.Zone)

		//		.WithMany().HasForeignKey(vr => vr.ZoneId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		//builder.HasOne(vr => vr.Wereda).WithMany().HasForeignKey(vr => vr.WeredaId).IsRequired()
		//	.OnDelete(DeleteBehavior.Restrict);

		//builder.HasOne(p => p.Kebele).WithMany().HasForeignKey(p => p.KebeleId).IsRequired().OnDelete(DeleteBehavior.Restrict);
		//builder.HasOne(o => o.Region)
		//       .WithMany(r => r.Owners)
		//       .HasForeignKey(o => o.RegionId)
		//       .IsRequired();



		//builder.HasOne(o => o.Zone)
		//       .WithMany(z => z.Owners)
		//       .HasForeignKey(o => o.ZoneId)
		//       .IsRequired();

		//builder.HasOne(o => o.Wereda)
		//       .WithMany(w=> w.Owners)
		//       .HasForeignKey(o => o.WeredaId)
		//       .IsRequired();

		//builder.HasOne(o => o.Kebele)
		//       .WithMany(k => k.Owners)
		//       .HasForeignKey(o => o.KebeleId)
		//       .IsRequired();

		builder.ToTable("TrainingCenter");
	}

	public class LicensePrintLogConfiguration : IEntityTypeConfiguration<LicensePrintLog>
	{
		public void Configure(EntityTypeBuilder<LicensePrintLog> builder)
		{
			builder.HasKey(p => p.LicensePrintLogId);

			builder.ToTable("LicensePrintLog");
		}
	}
}

