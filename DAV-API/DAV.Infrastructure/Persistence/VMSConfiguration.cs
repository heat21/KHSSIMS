using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models;
using DAV.Domain.Models.VMS;
using DAV.Domain.Models.VMS.VMSSetting;
using Microsoft.EntityFrameworkCore.Metadata;
using static DAV.Domain.Models.VMS.VehicleRegistration;
using DAV.Domain.Models.GMS;
using DAV.Domain.Models.Settings;

namespace DAV.Infrastructure.Persistence
{
    public class VMSConfiguration
	{
        public class PromotionPolicyConfig : IEntityTypeConfiguration<PromotionPolicy>
        {
            public void Configure(EntityTypeBuilder<PromotionPolicy> builder)
            {
                builder.ToTable("PromotionPolicies");  // Explicit table name
                builder.HasKey(p => p.Id);

                builder.Property(p => p.FromGrade).IsRequired();
                builder.Property(p => p.ToGrade).IsRequired();
                builder.Property(p => p.OverallPassMark)
                    .HasColumnType("decimal(5,2)")
                    .IsRequired();

                builder.HasMany(p => p.SubjectPassMarks)
                    .WithOne(s => s.PromotionPolicy)
                    .HasForeignKey(s => s.PromotionPolicyId)
                    .OnDelete(DeleteBehavior.Cascade);
            }
        }

        public class CurriculumCourseConfig : IEntityTypeConfiguration<CurriculumCourse>
        {
            public void Configure(EntityTypeBuilder<CurriculumCourse> builder)
            {
                builder.HasKey(c => c.Id);

                builder.Property(c => c.SubjectName)
                    .IsRequired()
                    .HasMaxLength(100);

                builder.Property(c => c.GradeLevel)
                    .IsRequired();

                builder.HasIndex(c => new { c.GradeLevel, c.SubjectName })
                    .IsUnique();

                // One CurriculumCourse can have many SubjectPassMarks
                builder.HasMany(c => c.SubjectPassMarks)
                    .WithOne(s => s.CurriculumCourse)
                    .HasForeignKey(s => s.CurriculumCourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            }
        }
        public class SubjectPassMarkConfig : IEntityTypeConfiguration<SubjectPassMark>
        {
            public void Configure(EntityTypeBuilder<SubjectPassMark> builder)
            {
                builder.HasKey(s => s.Id);

                builder.Property(s => s.PassMark)
                    .HasColumnType("decimal(5,2)");

                // Relationship with CurriculumCourse
                builder.HasOne(s => s.CurriculumCourse)
                    .WithMany(c => c.SubjectPassMarks)
                    .HasForeignKey(s => s.CurriculumCourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Relationship with PromotionPolicy
                builder.HasOne(s => s.PromotionPolicy)
                    .WithMany(p => p.SubjectPassMarks)
                    .HasForeignKey(s => s.PromotionPolicyId)
                    .OnDelete(DeleteBehavior.Cascade);

            }
        }
        public class FiscalYearConfig : IEntityTypeConfiguration<FiscalYear>
		{
			public void Configure(EntityTypeBuilder<FiscalYear> builder)
			{
				builder.HasKey(f => f.Id);
				builder.Property(f => f.Name).IsRequired().HasMaxLength(50);
				builder.Property(f => f.Status).IsRequired().HasConversion<string>();
				builder.HasMany(f => f.Semesters).WithOne(s => s.FiscalYear).OnDelete(DeleteBehavior.Cascade);

			}
		}
        public class SemesterConfig : IEntityTypeConfiguration<Semester>
        {
            public void Configure(EntityTypeBuilder<Semester> builder)
			{
				builder.HasKey(s => s.Id);
				builder.Property(s => s.Name).IsRequired().HasMaxLength(50);
				builder.HasMany(s => s.Periods).WithOne().OnDelete(DeleteBehavior.Cascade);
			}
		}
            public class VehicleRegistrationConfiguration : IEntityTypeConfiguration<VehicleRegistration>
		{

       
                public void Configure(EntityTypeBuilder<FiscalYear> builder)
                {
                    builder.HasKey(f => f.Id);
                    builder.Property(f => f.Name).IsRequired().HasMaxLength(50);
                    builder.Property(f => f.Status).IsRequired().HasConversion<string>();
                    builder.HasMany(f => f.Semesters).WithOne(s => s.FiscalYear).OnDelete(DeleteBehavior.Cascade);
                
            }
            public void Configure(EntityTypeBuilder<Semester> builder)
            {
                builder.HasKey(s => s.Id);
                builder.Property(s => s.Name).IsRequired().HasMaxLength(50);
                builder.HasMany(s => s.Periods).WithOne().OnDelete(DeleteBehavior.Cascade);
            }
            public void Configure(EntityTypeBuilder<VehicleRegistration> builder)
			{
				// Configure properties
				builder.Property(vr => vr.ServiceNumber).IsRequired().HasMaxLength(100);
				builder.Property(vr => vr.DeclarationNumber).HasMaxLength(50);
				builder.Property(vr => vr.BillOfLadingNumber).HasMaxLength(50);
				builder.Property(vr => vr.DeclarationRemovalNumber).HasMaxLength(50);
				builder.Property(vr => vr.EntryDate);
				builder.Property(vr => vr.TaxPaymentOrderPrice);
				builder.Property(vr => vr.Quantity);
                builder.Property(vr => vr.Percentage).HasMaxLength(10);
                builder.Property(vr => vr.CustomDutyPrice);
				builder.Property(vr => vr.SurTax);
				builder.Property(vr => vr.DeclarationValueAddedTax);
				builder.Property(vr => vr.DeclarationRemovalNumber).HasMaxLength(50);
				builder.Property(vr => vr.InvoicePrice);
				builder.Property(vr => vr.InvoiceValueAddedTax);
				builder.Property(vr => vr.InvoiceDate);
				builder.Property(vr => vr.ChassisNumber).IsRequired().HasMaxLength(50);
				builder.Property(vr => vr.EngineNumber).IsRequired().HasMaxLength(50);
				builder.Property(vr => vr.AuctionPrice);
				builder.Property(vr => vr.AuctionDate);
				builder.Property(vr => vr.AuctionStampDuty);
				builder.Property(vr => vr.StampDutyPrice);
				builder.Property(vr => vr.StartingPrice);
				builder.Property(vr => vr.DutyFree);
                builder.Property(vr => vr.IsItTrailer);

                builder.Property(vr => vr.StampDuty);
				builder.HasKey(vr => vr.VehicleRegistrationId);
					//.HasName("PK_VehicleRegistration");

				// Configure relationships
				//builder.HasMany(vr => vr.Owners)
				//	.WithOne(o => o.VehicleRegistration)
				//	.HasForeignKey(o=> o.VehicleRegistrationId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
				//builder.HasMany(vr => vr.PlateNumberIssuances)
				//	.WithOne(p => p.VehicleRegistration)
				//	.HasForeignKey(p => p.VehicleRegistrationId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);

				//builder.HasMany(vr => vr.FileAttachments)
				//	.WithOne(fa => fa.VehicleRegistration)
				//	.HasForeignKey(fa => fa.VehicleRegistrationId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Cascade);

				builder.ToTable("VehicleRegistration");

			}
		}
		public class FileAttachmentConfiguration : IEntityTypeConfiguration<FileAttachment>
		{
			public void Configure(EntityTypeBuilder<FileAttachment> builder)
			{
				// Configure properties
				builder.HasKey(fa => fa.FileAttachmentId);
				builder.Property(fa => fa.FilePath).IsRequired();
				builder.Property(fa => fa.FileName).IsRequired();
				builder.Property(fa => fa.FileSize);
				builder.Property(fa => fa.ContentType);
            }
		}
        public class GlobalOperationLogConfiguration : IEntityTypeConfiguration<GlobalOperationLog>
        {
            public void Configure(EntityTypeBuilder<GlobalOperationLog> builder)
            {
                // Configure properties
                builder.HasKey(go => go.GlobalOperationLogId);
                builder.Property(go => go.Description).IsRequired();
                builder.Property(go => go.IpAddress).IsRequired();
                builder.Property(go => go.Module);
                builder.Property(go => go.TimeAccessed);
                builder.Property(go => go.Status);
                builder.Property(go => go.UserName);
                builder.Property(go => go.Type);



            }
        }

        public class VehicleTransferOutConfiguration : IEntityTypeConfiguration<VehicleTransferOut>
        {
            public void Configure(EntityTypeBuilder<VehicleTransferOut> builder)
            {
                // Configure properties
                builder.HasKey(go => go.VehicleTransferOutId);
                builder.Property(go => go.IsTransfered);
                builder.Property(go => go.WeredaId);
                builder.Property(go => go.TransferedDate);
                builder.Property(go => go.ZoneId);
                builder.Property(go => go.RegionId);
                builder.Property(go => go.TransferedReason);
                builder.Property(go => go.CountryId);
                builder.Property(go => go.ExamPlaceId);



            }
        }

        public class AccidentTypeConfiguration : IEntityTypeConfiguration<AccidentType>
		{
			public void Configure(EntityTypeBuilder<AccidentType> entity)
			{
				entity.HasKey(e => e.AccidentTypeId)
					.HasName("PK__Accident__DF01314A8ECD760E");

				entity.ToTable("AccidentType");

				//entity.Property(e => e.AccidentTypeId).HasColumnName("AccidentTypeID");

				entity.Property(e => e.AccidentTypeName)
					.HasMaxLength(255)
					.IsUnicode(false);
			}
		}
		public class VehicleInspectionConfiguration : IEntityTypeConfiguration<VehicleInspection>
		{
			public void Configure(EntityTypeBuilder<VehicleInspection> builder)
			{
				// Configure properties
				builder.HasKey(vi => vi.VehicleInspectionId);
				//builder.Property(vi => vi.InspectionInstitution).IsRequired();
				builder.Property(vi => vi.InspectionNumber);
				builder.Property(vi => vi.VerifiedService);
				builder.Property(vi => vi.InspectionDate).IsRequired();
				builder.Property(vi => vi.CustomDutyPeriod).IsRequired();
				builder.Property(vi => vi.Note);
				builder.Property(vi => vi.FrontBoardSize);
				builder.Property(vi => vi.BackBoardSize);
				builder.Property(vi => vi.VehicleColor);
				builder.Property(vi => vi.LoadUnit);
				builder.Property(vi => vi.OrderNumber);
				//builder.Property(vi => vi.VehicleType);
				//builder.Property(vi => vi.ServiceType).IsRequired();
				builder.Property(vi => vi.VerifiedLoadSize);
				//builder.Property(vi => vi.TechnicianName).IsRequired();
				builder.Property(vi => vi.InspectionTableNumber).IsRequired();
				builder.Property(vi => vi.CustomDutyWorkerNumber);
				builder.Property(vi => vi.InspectionMachineNumber);
				builder.Property(vi => vi.TownRegionWorkerNumber);


				//builder.HasOne(vi => vi.VehicleModel)
				//	.WithMany()
				//	.HasForeignKey(vi => vi.VehicleModelId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);

				//builder.HasOne(vi => vi.PlateNumberIssuance)
				//	.WithMany()
				//	.HasForeignKey(vi => vi.PlateNumberIssuanceId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);

				//builder.HasOne(vi => vi.VehicleRegistration)
				//	.WithMany()
				//	.HasForeignKey(vi => vi.VehicleRegistrationId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
				//builder.HasMany(vi => vi.InspectionCheckLists)
				//	.WithOne()
				//	.HasForeignKey(ic => ic.InspectionCheckListId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Cascade);

				//builder.HasOne(vi => vi.ServiceTypes)
				//	.WithMany()
				//	.HasForeignKey(vi => vi.ServiceTypeId)
				//	.IsRequired();

				//builder.HasOne(vi => vi.VehicleInspectionReasons)
				//    .WithMany()
				//    .HasForeignKey(vi => vi.VehicleInspectionReasonId)
				//    .IsRequired();


			}
		}
        public class AnnualInspectionConfiguration : IEntityTypeConfiguration<AnnualInspection>
        {
            public void Configure(EntityTypeBuilder<AnnualInspection> builder)
            {
                // Configure properties
                builder.HasKey(vi => vi.AnnualInspectionId);
                //builder.Property(vi => vi.InspectionInstitution).IsRequired();
               

                //builder.HasOne(vi => vi.VehicleModel)
                //	.WithMany()
                //	.HasForeignKey(vi => vi.VehicleModelId)
                //	.IsRequired()
                //	.OnDelete(DeleteBehavior.Restrict);

                //builder.HasOne(vi => vi.PlateNumberIssuance)
                //	.WithMany()
                //	.HasForeignKey(vi => vi.PlateNumberIssuanceId)
                //	.IsRequired()
                //	.OnDelete(DeleteBehavior.Restrict);

                //builder.HasOne(vi => vi.VehicleRegistration)
                //	.WithMany()
                //	.HasForeignKey(vi => vi.VehicleRegistrationId)
                //	.IsRequired()
                //	.OnDelete(DeleteBehavior.Restrict);
                //builder.HasMany(vi => vi.InspectionCheckLists)
                //	.WithOne()
                //	.HasForeignKey(ic => ic.InspectionCheckListId)
                //	.IsRequired()
                //	.OnDelete(DeleteBehavior.Cascade);

                //builder.HasOne(vi => vi.ServiceTypes)
                //	.WithMany()
                //	.HasForeignKey(vi => vi.ServiceTypeId)
                //	.IsRequired();

                //builder.HasOne(vi => vi.VehicleInspectionReasons)
                //    .WithMany()
                //    .HasForeignKey(vi => vi.VehicleInspectionReasonId)
                //    .IsRequired();


            }
        }
        public class AnnualInspectionforSpecialCaseVehicleConfiguration : IEntityTypeConfiguration<AnnualInspectionforSpecialCase>
        {
            public void Configure(EntityTypeBuilder<AnnualInspectionforSpecialCase> builder)
            {
                // Configure properties
                builder.HasKey(vi => vi.AnnualInspectionSpecialCaseVehicleId);
                //builder.Property(vi => vi.InspectionInstitution).IsRequired();

                builder.Property(vi => vi.PlateNumber);
                builder.Property(vi => vi.EngineNumber);
                builder.Property(vi => vi.ChasisNumber);
              

                //builder.HasOne(vi => vi.VehicleModel)
                //	.WithMany()
                //	.HasForeignKey(vi => vi.VehicleModelId)
                //	.IsRequired()
                //	.OnDelete(DeleteBehavior.Restrict);

                //builder.HasOne(vi => vi.PlateNumberIssuance)
                //	.WithMany()
                //	.HasForeignKey(vi => vi.PlateNumberIssuanceId)
                //	.IsRequired()
                //	.OnDelete(DeleteBehavior.Restrict);

                //builder.HasOne(vi => vi.VehicleRegistration)
                //	.WithMany()
                //	.HasForeignKey(vi => vi.VehicleRegistrationId)
                //	.IsRequired()
                //	.OnDelete(DeleteBehavior.Restrict);
                //builder.HasMany(vi => vi.InspectionCheckLists)
                //	.WithOne()
                //	.HasForeignKey(ic => ic.InspectionCheckListId)
                //	.IsRequired()
                //	.OnDelete(DeleteBehavior.Cascade);

                //builder.HasOne(vi => vi.ServiceTypes)
                //	.WithMany()
                //	.HasForeignKey(vi => vi.ServiceTypeId)
                //	.IsRequired();

                //builder.HasOne(vi => vi.VehicleInspectionReasons)
                //    .WithMany()
                //    .HasForeignKey(vi => vi.VehicleInspectionReasonId)
                //    .IsRequired();


            }
        }
        public class InspectorRegistrationConfiguration : IEntityTypeConfiguration<InspectorRegistration>
		{
			public void Configure(EntityTypeBuilder<InspectorRegistration> builder)
			{
				builder.ToTable("InspectorRegistrations"); // Table name for the InspectorTechnicianRegistration entity

				builder.HasKey(i => i.InspectorRegistrationId); // Set the primary key

				builder.Property(i => i.InspectorRegistrationCode).IsRequired(); // Configure InspectorTechnicianRegistrationCode as required
				builder.Property(i => i.FristName).IsRequired(); // Configure FristName as required
				builder.Property(i => i.MiddleName); // Configure MiddleName
				builder.Property(i => i.LastName).IsRequired(); // Configure LastName as required
				builder.Property(i => i.UserName); // Configure UserName
				builder.Property(i => i.Gender).IsRequired(); // Configure Gender as required
				builder.Property(i => i.HouseNumber); // Configure HouseNumber
				builder.Property(i => i.PhoneNumber).IsRequired(); // Configure PhoneNumber as required
				builder.Property(i => i.Remark); // Configure Remark

				// Configure relationships
				builder.HasOne(i => i.Country)
					   .WithMany()
					   .HasForeignKey(i => i.CountryId)
					   .IsRequired();

				builder.HasOne(i => i.Region)
					   .WithMany()
					   .HasForeignKey(i => i.RegionId)
					   .IsRequired();

				builder.HasOne(i => i.Zone)
					   .WithMany()
					   .HasForeignKey(i => i.ZoneId)
					   .IsRequired();

				builder.HasOne(i => i.Wereda)
					   .WithMany()
					   .HasForeignKey(i => i.WeredaId)
					   .IsRequired();

				builder.HasOne(i => i.Kebele)
					   .WithMany()
					   .HasForeignKey(i => i.KebeleId)
					   .IsRequired();
			}
		}

        public class VehicleInspectionReasonConfiguration : IEntityTypeConfiguration<VehicleInspectionReason>
		{
			public void Configure(EntityTypeBuilder<VehicleInspectionReason> builder)
			{
				// Configure properties
				builder.HasKey(vir => vir.VehicleInspectionReasonId);
				builder.Property(vir => vir.InspectionReasonCode).IsRequired();
				builder.Property(vir => vir.Description).IsRequired();
				builder.Property(vir => vir.LocalLanguageDescription).IsRequired();
			}
		}

		public class VehiclePriceEstimationConfiguration : IEntityTypeConfiguration<VehiclePriceEstimation>
		{
			public void Configure(EntityTypeBuilder<VehiclePriceEstimation> builder)
			{
				builder.ToTable("VehiclePriceEstimations"); // Table name for the VehiclePriceEstimation entity

				builder.HasKey(v => v.VehiclePriceEstimationId); // Set the primary key

				builder.Property(v => v.LoadSize).IsRequired(); // Configure LoadSize as required
				builder.Property(v => v.LoadAmount).IsRequired(); // Configure LoadAmount as required
				builder.Property(v => v.CustomDutyPaymentOrderPrice).IsRequired(); // Configure CustomDutyPaymentOrderPrice as required
				builder.Property(v => v.SGS).IsRequired(); // Configure SGS as required
				builder.Property(v => v.EstimationDate).IsRequired(); // Configure Estimationdate as required
				builder.Property(v => v.PriceOffered).IsRequired(); // Configure PriceOffered as required
				builder.Property(v => v.InitialPrice).IsRequired(); // Configure InitialPrice as required
				builder.Property(v => v.SellingEstimatedPrice).IsRequired(); // Configure SellingEstimatedPrice as required
				builder.Property(v => v.LastEstimationPrice).IsRequired(); // Configure LastEstimationPrice as required
				builder.Property(v => v.ReportType).IsRequired(); // Configure ReportType as required
				builder.Property(v => v.IsResultIGiven).IsRequired(); // Configure IsResultIGiven as required
				builder.Property(v => v.LetterNumber); // Configure LetterNumber

				// Configure relationships
				//builder.HasMany(v => v.VehiclePriceEstimationReasons)
				//	   .WithOne(v=>v.VehiclePriceEstimation)
				//	   .HasForeignKey(v => v.VehiclePriceEstimationId)
				//	   .IsRequired();

				//builder.HasOne(v => v.InflationAdjustment)
				//	   .WithOne()
				//	   .HasForeignKey<VehiclePriceEstimation>(v => v.InflationAdjustmentId)
				//	   .IsRequired();

				//builder.HasOne(v => v.DepreciationAdjustment)
				//	   .WithOne()
				//	   .HasForeignKey<VehiclePriceEstimation>(v => v.DepreciationAdjustmentId)
				//	   .IsRequired();

				////builder.HasOne(v => v.ServiceType)
				////	   .WithOne()
				////	   .HasForeignKey<VehiclePriceEstimation>(v => v.ServiceTypeId)
				////	   .IsRequired();

				//builder.HasOne(v => v.CountryMade)
				//	   .WithOne()
				//	   .HasForeignKey<VehiclePriceEstimation>(v => v.CountryMadeId)
				//	   .IsRequired();

				//builder.HasOne(v => v.CompanyMade)
				//	   .WithOne()
				//	   .HasForeignKey<VehiclePriceEstimation>(v => v.CompanyMadeId)
				//	   .IsRequired();
			}
		}
		public class VehicleOwnershipTransferConfiguration : IEntityTypeConfiguration<VehicleOwnershipTransfer>
		{
			public void Configure(EntityTypeBuilder<VehicleOwnershipTransfer> builder)
			{
				// Configure properties
				builder.HasKey(vot => vot.VehicleOwnershipTransferId);
				// Configure relationships
				//builder.HasOne(vot => vot.VehiclePriceEstimation)
				//	.WithOne()
				//	.HasForeignKey<VehicleOwnershipTransfer>(vot => vot.VehiclePriceEstimationId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
			}
		}
		public class VehicleOwnershipCertificateConfiguration : IEntityTypeConfiguration<VehicleOwnershipCertificate>
		{
			public void Configure(EntityTypeBuilder<VehicleOwnershipCertificate> builder)
			{
				// Configure base class properties
				// Configure properties
				builder.HasKey(voc => voc.VehicleOwnershipCertificateId);
				//builder.Property(voc => voc.VehicleType).IsRequired();
				builder.Property(voc => voc.OwnershipNumber).IsRequired();
				builder.Property(voc => voc.IssueDate).IsRequired();
				//// Configure relationships
				//builder.HasOne(voc => voc.PlateNumberIssuance)
				//	.WithOne()
				//	.HasForeignKey<VehicleOwnershipCertificate>(voc => voc.PlateNumberIssuanceId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
				//builder.HasOne(voc => voc.VehicleInspection)
				//	.WithOne()
				//	.HasForeignKey<VehicleOwnershipCertificate>(voc => voc.VehicleInspectionId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
			}
		}
		public class VehicleModelConfiguration : IEntityTypeConfiguration<VehicleModel>
		{
			public void Configure(EntityTypeBuilder<VehicleModel> builder)
			{
				// Configure base class properties
				// Configure properties
				builder.HasKey(vm => vm.VehicleModelId);
				builder.Property(vm => vm.Model).IsRequired();
				builder.Property(vm => vm.Width).IsRequired();
				builder.Property(vm => vm.Width).IsRequired();
				builder.Property(vm => vm.Height).IsRequired();
				builder.Property(vm => vm.FrontBoardSize).IsRequired();
				builder.Property(vm => vm.AxelLength).IsRequired();
				builder.Property(vm => vm.EngineCapacity).IsRequired();
				builder.Property(vm => vm.CylinderQuantity).IsRequired();
				builder.Property(vm => vm.HorsePower).IsRequired();
				builder.Property(vm => vm.FuelType).IsRequired();
				builder.Property(vm => vm.ManfacturerFactory).IsRequired();
				builder.Property(vm => vm.TyerFrontType).IsRequired();
				builder.Property(vm => vm.TyerRearType).IsRequired();
				builder.Property(vm => vm.TyerFrontQuantity).IsRequired();
				builder.Property(vm => vm.TyerRearQuantity).IsRequired();
				builder.Property(vm => vm.AxleFrontQuantity).IsRequired();
				builder.Property(vm => vm.AxleRearQuantity).IsRequired();
				builder.Property(vm => vm.Totalweight).IsRequired();
				builder.Property(vm => vm.Unitweight).IsRequired();
				builder.Property(vm => vm.LoadSize).IsRequired();
				builder.Property(vm => vm.LoadAmount).IsRequired();
				builder.Property(vm => vm.DrivingType).IsRequired();
				builder.Property(vm => vm.MarshType).IsRequired();
			}
		}

		public class VehicleInjunctionConfiguration : IEntityTypeConfiguration<VehicleInjunction>
		{
			public void Configure(EntityTypeBuilder<VehicleInjunction> builder)
			{
				// Configure properties
				builder.HasKey(vi => vi.VehicleInjunctionId);
				builder.Property(vi => vi.InjunctionDate);
				builder.Property(vi => vi.InjunctionLetterReceptionDate);
				builder.Property(vi => vi.InjunctionReferenceNumber);
				builder.Property(vi => vi.InjunctionAmount);
				//builder.Property(vi => vi.EnjoinedBy).IsRequired();
				builder.Property(vi => vi.InjunctionLiftedDate);
				builder.Property(vi => vi.InjunctionDuration);
				builder.Property(vi => vi.InjunctionLiftedReceivedDate);
				builder.Property(vi => vi.InjunctionLiftedReferenceNumber);
				//builder.Property(vi => vi.InjunctionLiftingBody).IsRequired();
				builder.Property(vi => vi.InjunctionRemark);
				builder.Property(vi => vi.InjunctionLiftingRemark);
				builder.Property(vi => vi.Appendix);

				//// Configure foreign keys
				//builder.HasOne(vi => vi.VehicleOwnershipCertificate)
				//	.WithMany()
				//	.HasForeignKey(vi => vi.VehicleOwnershipCertificateId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
				//builder.HasOne(vi => vi.VehicleInjunctionReason)
				//	.WithMany()
				//	.HasForeignKey(vi => vi.VehicleInjunctionReasonID)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
				//// Configure table name
				builder.ToTable("VehicleInjunctions");
			}
		}
        public class VehicleInjunctionReasonConfiguration : IEntityTypeConfiguration<VehicleInjunctionReason>
        {
            public void Configure(EntityTypeBuilder<VehicleInjunctionReason> builder)
            {
                builder.ToTable("VehicleInjunctionReasons"); // Table name for the VehicleInjunctionReason entity

                builder.HasKey(v => v.VehicleInjunctionReasonId); // Set the primary key

                builder.Property(v => v.InjunctionReasonCode).IsRequired(); // Configure InjunctionReasonCode as required
                builder.Property(v => v.Description).IsRequired(); // Configure Description as required
                builder.Property(v => v.LocalLanguageDescription).IsRequired(); // Configure LocalLanguageDescription as required
            }
        }
        public class ThridPartyRegistrationConfiguration : IEntityTypeConfiguration<ThirdPartyRegistration>
		{
			public void Configure(EntityTypeBuilder<ThirdPartyRegistration> builder)
			{
				// Configure properties
				builder.HasKey(tpr => tpr.ThirdPartyRegistrationId);
				builder.Property(tpr => tpr.Code);
				builder.Property(tpr => tpr.Name).IsRequired();
				builder.Property(tpr => tpr.ThirdPartyCategoryId).IsRequired();
				// Configure foreign key
				//builder.HasOne(tpr => tpr.Category)
				//	.WithMany()
				//	.HasForeignKey(tpr => tpr.ThridPartyCategoryId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
				// Configure table name
				builder.ToTable("ThridPartyRegistrations");
			}
		}
        public class InspectionInstitutionConfiguration : IEntityTypeConfiguration<InspectionInstitution>
        {
            public void Configure(EntityTypeBuilder<InspectionInstitution> builder)
            {
                // Configure properties
                builder.HasKey(tpr => tpr.InspectionInstitutionId);
                builder.Property(tpr => tpr.Name).IsRequired(); 
                builder.Property(tpr => tpr.LocalName).IsRequired();
                builder.Property(tpr => tpr.PhoneNumber).IsRequired();
                builder.Property(tpr => tpr.PhysicalAddress).IsRequired();

                // Configure table name
                builder.ToTable("InspectionInstitutions");
            }
        }
        public class InspectionTechnicianConfiguration : IEntityTypeConfiguration<InspectionTechnician>
        {
            public void Configure(EntityTypeBuilder<InspectionTechnician> builder)
            {
                // Configure properties
                builder.HasKey(tpr => tpr.InspectionTechnicianId);
                builder.Property(tpr => tpr.FullName).IsRequired();
                builder.Property(tpr => tpr.FullNameLocal).IsRequired();
                builder.Property(tpr => tpr.PhoneNumber).IsRequired();
                builder.Property(tpr => tpr.Address).IsRequired();

                // Configure table name
                builder.ToTable("InspectionInstitutions");
            }
        }
        public class ThirdPartyCategoryConfiguration : IEntityTypeConfiguration<ThirdPartyCategory>
		{
			public void Configure(EntityTypeBuilder<ThirdPartyCategory> builder)
			{
				builder.ToTable("ThirdPartyCategories"); // Table name for the ThirdPartyCategory entity

				builder.HasKey(t => t.ThirdPartyCategoryId); // Set the primary key

				builder.Property(t => t.CategoryCode).IsRequired().HasMaxLength(20); // Configure CategoryCode as required with a maximum length of 20 characters
				builder.Property(t => t.CategoryDescription).IsRequired().HasMaxLength(100); // Configure CategoryDescription as required with a maximum length of 100 characters
				builder.Property(t => t.LocalLanguageDescription).IsRequired().HasMaxLength(100); // Configure LocalLanguageDescription as required with a maximum length of 100 characters
			}
		}
		public class PlateNumberReturnConfiguration : IEntityTypeConfiguration<PlateNumberReturn>
		{
			public void Configure(EntityTypeBuilder<PlateNumberReturn> builder)
			{
				// Configure base class properties
				// builder.ConfigureAuditableEntity();
				// Configure properties
				builder.HasKey(pnr => pnr.PlateNumberReturnId);
				builder.Property(pnr => pnr.ActualPlateNumberReturnDate).IsRequired();
				//builder.Property(pnr => pnr.VehicleRegistrationId).IsRequired();

				//// Configure foreign key
				//builder.HasOne(pnr => pnr.VehicleRegistration)
				//	.WithMany()
				//	.HasForeignKey(pnr => pnr.VehicleRegistrationId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
				//// Configure table name
				//builder.ToTable("PlateNumberReturns");
			}
		}
		public class PlateNumberIssuanceConfiguration : IEntityTypeConfiguration<PlateNumberIssuance>
		{
			public void Configure(EntityTypeBuilder<PlateNumberIssuance> builder)
			{
				builder.ToTable("PlateNumberIssuances"); // Table name for the PlateNumberIssuance entity

				builder.HasKey(p => p.PlateNumberIssuanceId); // Set the primary key

				builder.Property(p => p.PlateNumber).IsRequired(); // Configure PlateNumber as required
				builder.Property(p => p.PlateNumberIssuanceDate).IsRequired(); // Configure PlateNumberIssuanceDate as required
				builder.Property(p => p.PlateNumberReturnDate);// Configure PlateNumberReturnDate
                builder.Property(p => p.IsTemporary);
                
                // Configure relationships
        //        builder.HasOne(p => p.Major)
					   //.WithMany()
					   //.HasForeignKey(p => p.MajorId)
					   //.IsRequired();

				//builder.HasOne(p => p.VehicleRegistration)
				//   .WithMany()
				//   .HasForeignKey(p => p.VehicleRegistrationId)
				//   .IsRequired();
			}
		}
		public class LetterServiceConfiguration : IEntityTypeConfiguration<LetterService>
		{
			public void Configure(EntityTypeBuilder<LetterService> builder)
			{
				builder.ToTable("LetterServices"); // Table name for the LetterService entity

				builder.HasKey(l => l.LetterServiceId); // Set the primary key

				builder.Property(l => l.LetterRequester).IsRequired(); // Configure LetterRequester as required
				builder.Property(l => l.LetterRequestNumber).IsRequired(); // Configure LetterRequestNumber as required
				builder.Property(l => l.LetterRequestDate).IsRequired(); // Configure LetterRequestDate as required
				builder.Property(l => l.LetterResponseNumber).IsRequired(); // Configure LetterResponseNumber as required
				builder.Property(l => l.LetterResponseDate).IsRequired(); // Configure LetterResponseDate as required
				builder.Property(l => l.LetterContent).IsRequired(); // Configure LetterContent as required
				builder.Property(l => l.ResponseLetterNumber).IsRequired(); // Configure ResponseLetterNumber as required
				builder.Property(l => l.TransferDate).IsRequired(); // Configure TransferDate as required

				builder.Property(l => l.LetterServiceNote).HasMaxLength(500); // Configure LetterSeviceNote with a maximum length of 500 characters

				// Configure relationships
				//builder.HasOne(l => l.LetterRequestingRegistration)
				//	   .WithMany()
				//	   .HasForeignKey(l => l.LetterRequestingRegistrationId)
				//	   .IsRequired();

				//builder.HasOne(l => l.VehicleOwnershipCertificate)
				//	   .WithMany()
				//	   .HasForeignKey(l => l.VehicleOwnershipCertificateId)
				//	   .IsRequired();

				//builder.HasOne(l => l.LetterType)
				//	   .WithMany()
				//	   .HasForeignKey(l => l.LetterTypeId)
				//	   .IsRequired();
			}
		}
		public class InspectionCheckListConfiguration : IEntityTypeConfiguration<InspectionCheckList>
		{
			public void Configure(EntityTypeBuilder<InspectionCheckList> builder)
			{
				// Configure base class properties
				//builder.ConfigureAuditableEntity();
				// Configure properties
				builder.HasKey(icl => icl.InspectionCheckListId);
				builder.Property(icl => icl.RollNumber).IsRequired();
				builder.Property(icl => icl.InspectionList).IsRequired();
				builder.Property(icl => icl.InspectionResultDescription);
				//builder.Property(icl => icl.VehicleInspectionId).IsRequired();
				// Configure foreign key for VehicleInspection
				//builder.HasOne(icl => icl.VehicleInspection)
				//	.WithMany()
				//	.HasForeignKey(icl => icl.VehicleInspectionId)
				//	.IsRequired();
                // Configure table name
                builder.ToTable("InspectionCheckLists");
			}
		}
		public class DutyFreeVehicleServiceConfiguration : IEntityTypeConfiguration<DutyFreeVehicleService>
		{
			public void Configure(EntityTypeBuilder<DutyFreeVehicleService> builder)
			{
				// Configure base class properties
				//builder.ConfigureAuditableEntity();
				// Configure properties
				builder.HasKey(dfvs => dfvs.DutyFreeVehicleServiceId);
				builder.Property(dfvs => dfvs.DutyType).IsRequired();
				builder.Property(dfvs => dfvs.ServiceNumber).IsRequired();
				builder.Property(dfvs => dfvs.DutyFreeAllowanceLetterNumber).IsRequired();
				builder.Property(dfvs => dfvs.DutyFreeIssueDate).IsRequired();
				builder.Property(dfvs => dfvs.DutyFreeReason).IsRequired();
				builder.Property(dfvs => dfvs.DutyFreeIssueNote);
				builder.Property(dfvs => dfvs.IsDutyFreeApproved).IsRequired();
				builder.Property(dfvs => dfvs.DutyFreeReleaseLetterNumber).IsRequired();
				builder.Property(dfvs => dfvs.DutyFreeReleaseDate).IsRequired();
				builder.Property(dfvs => dfvs.DutyFreeReleaseReason);
				builder.Property(dfvs => dfvs.DutyFreeReleaseNote);
				builder.Property(dfvs => dfvs.IsDutyFreeReleased).IsRequired();
				builder.Property(dfvs => dfvs.VehicleOwnershipCertificateId).IsRequired();

				// Configure foreign key for VehicleOwnershipCertificate
				//builder.HasOne(dfvs => dfvs.VehicleOwnershipCertificate)
				//	.WithMany()
				//	.HasForeignKey(dfvs => dfvs.VehicleOwnershipCertificateId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);

				//// Configure table name

				builder.ToTable("DutyFreeVehicleServices");
			}
		}
		public class ServiceTypeConfiguration : IEntityTypeConfiguration<ServiceType>
		{
			public void Configure(EntityTypeBuilder<ServiceType> builder)
			{
				builder.ToTable("ServiceTypes"); // Table name for the ServiceType entity

				builder.HasKey(s => s.ServiceTypeId); // Set the primary key

				builder.Property(s => s.Code).HasMaxLength(20); // Configure Code with a maximum length of 20 characters
				builder.Property(s => s.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(s => s.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters

				builder.Property(s => s.Point).HasColumnType("decimal(18,2)").IsRequired(); // Configure Point as decimal(18,2) and required

				//builder.Property(s => s.CapacityUnit).IsRequired(); // Configure CapacityUnit as required
				//builder.Property(s => s.MinCapacity).IsRequired(); // Configure MinCapacity as required
				//builder.Property(s => s.MaxCapacity).IsRequired(); // Configure MaxCapacity as required

				// Configure foreign key relationship
				//builder.HasOne(s => s.VehicleType)
				//	   .WithMany()
				//	   .HasForeignKey(s => s.VehicleTypeId)
				//	   .IsRequired();
			}
		}
		public class PlateSizeConfiguration : IEntityTypeConfiguration<PlateSize>
		{
			public void Configure(EntityTypeBuilder<PlateSize> builder)
			{
				builder.ToTable("PlateSizes"); // Set the table name for the PlateSize entity
				builder.HasKey(ps => ps.PlateSizeId); // Set the primary key
				builder.Property(ps => ps.PlateWidth).HasColumnType("decimal(18, 2)"); // Set the data type and precision for PlateWidth
				builder.Property(ps => ps.PlateHeight).HasColumnType("decimal(18, 2)"); // Set the data type and precision for PlateHeight
				builder.Property(ps => ps.PlateDescription).HasMaxLength(100); // Set the maximum length for PlateDescription
			}
		}
		public class InflationAdjustmentConfiguration : IEntityTypeConfiguration<InflationAdjustment>
		{
			public void Configure(EntityTypeBuilder<InflationAdjustment> builder)
			{
				builder.ToTable("InflationAdjustments"); // Set the table name for the InflationAdjustment entity
				builder.HasKey(ia => ia.InflationAdjustmentId); // Set the primary key
				builder.Property(ia => ia.ServicePeriod).HasColumnType("decimal(18, 2)"); // Set the data type and precision for ServicePeriod
				builder.Property(ia => ia.InflationAdjustmentPoint).HasColumnType("decimal(18, 2)"); // Set the data type and precision for InflationAdjustmentPoint
			}
		}
		public class DepreciationAdjustmentConfiguration : IEntityTypeConfiguration<DepreciationAdjustment>
		{
			public void Configure(EntityTypeBuilder<DepreciationAdjustment> builder)
			{
				builder.ToTable("DepreciationAdjustments"); // Set the table name for the DepreciationAdjustment entity
				builder.HasKey(da => da.DepreciationAdjustmentId); // Set the primary key
				builder.Property(da => da.ServicePeriod).HasColumnType("decimal(18, 2)"); // Set the data type and precision for ServicePeriod
				builder.Property(da => da.DepreciationAdjustmentPoint).HasColumnType("decimal(18, 2)"); // Set the data type and precision for DepreciationAdjustmentPoint
			}
		}
		public class CountryMadeConfiguration : IEntityTypeConfiguration<CountryMade>
		{
			public void Configure(EntityTypeBuilder<CountryMade> builder)
			{
				builder.ToTable("CountryMade"); // Set the table name for the CountryMade entity
				builder.HasKey(cm => cm.CountryMadeId); // Set the primary key
				builder.Property(cm => cm.CountryMadeName).IsRequired().HasMaxLength(100); // Configure CountryMadeName as required and with a maximum length of 100 characters
				builder.Property(cm => cm.CountryMadeCode).IsRequired().HasMaxLength(10); // Configure CountryMadeCode as required and with a maximum length of 10 characters
				builder.Property(cm => cm.CountryMadePoint).HasColumnType("decimal(18, 2)"); // Set the data type and precision for CountryMadePoint
			}
		}
		public class CompanyMadeConfiguration : IEntityTypeConfiguration<CompanyMade>
		{
			public void Configure(EntityTypeBuilder<CompanyMade> builder)
			{
				builder.ToTable("CompanyMade"); // Set the table name for the CompanyMade entity
				builder.HasKey(cm => cm.CompanyMadeId); // Set the primary key
				builder.Property(cm => cm.CompanyMadeName).IsRequired().HasMaxLength(100); // Configure CompanyMadeName as required and with a maximum length of 100 characters
				builder.Property(cm => cm.CompanyMadeCode).IsRequired().HasMaxLength(10); // Configure CompanyMadeCode as required and with a maximum length of 10 characters
				builder.Property(cm => cm.CompanyMadePoint).HasColumnType("decimal(18, 2)"); // Set the data type and precision for CompanyMadePoint

				// Configure the relationship with ServiceType
				//builder.HasOne(cm => cm.ServiceType).WithMany()
				//	.HasForeignKey(cm => cm.ServiceTypeId)
				//	.IsRequired()
				//	.OnDelete(DeleteBehavior.Restrict);
			}
		}
		public class VehiclePriceEstimationReasonConfiguration : IEntityTypeConfiguration<VehiclePriceEstimationReason>
		{
			public void Configure(EntityTypeBuilder<VehiclePriceEstimationReason> builder)
			{
				builder.ToTable("VehiclePriceEstimationReasons"); // Table name for the VehiclePriceEstimationReason entity

				builder.HasKey(v => v.VehiclePriceEstimationReasonId); // Set the primary key
				builder.Property(v => v.PriceEstimationReason).IsRequired(); // Assuming PriceEstimationReason is required
				builder.Property(v => v.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(v => v.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters
			}
		}
		public class VehicleTypeConfiguration : IEntityTypeConfiguration<VehicleType>
		{
			public void Configure(EntityTypeBuilder<VehicleType> builder)
			{
				builder.ToTable("VehicleType"); // Table name for the VehicleType entity

				builder.HasKey(v => v.VehicleTypeId); // Set the primary key

				builder.Property(v => v.Code).HasMaxLength(20); // Configure Code with a maximum length of 20 characters
				builder.Property(v => v.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(v => v.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters

				//// Configure foreign key relationship
				//builder.HasOne(v => v.VehiclePlateCategory)
				//	   .WithMany()
				//	   .HasForeignKey(v => v.VehiclePlateCategoryId);
			}
		}
		public class VehiclePlateCategoryConfiguration : IEntityTypeConfiguration<VehiclePlateCategory>
		{
			public void Configure(EntityTypeBuilder<VehiclePlateCategory> builder)
			{
				builder.ToTable("VehiclePlateCategory"); // Table name for the VehiclePlateCategory entity

				builder.HasKey(v => v.VehiclePlateCategoryId); // Set the primary key

				builder.Property(v => v.VehiclePlateCategoryCode).HasMaxLength(20); // Configure VehiclePlateCategoryCode with a maximum length of 20 characters
				builder.Property(v => v.Description); // Configure Description
				builder.Property(v => v.LocalLanguageDescription); // Configure LocalLanguageDescription
			}
		}
		public class MinorConfiguration : IEntityTypeConfiguration<Minor>
		{
			public void Configure(EntityTypeBuilder<Minor> builder)
			{
				builder.ToTable("Minor"); // Table name for the Minor entity

				builder.HasKey(m => m.MinorId); // Set the primary key

				builder.Property(m => m.MinorCode).HasMaxLength(20); // Configure MinorCode with a maximum length of 20 characters
				builder.Property(m => m.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(m => m.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters

				// Configure foreign key relationship
				//builder.HasOne(m => m.Major)
				//	   .WithMany()
				//	   .HasForeignKey(m => m.MajorId)
				//	   .IsRequired();
			}
		}
		public class MajorConfiguration : IEntityTypeConfiguration<Major>
		{
			public void Configure(EntityTypeBuilder<Major> builder)
			{
				builder.ToTable("Major"); // Table name for the Major entity

				builder.HasKey(m => m.MajorId); // Set the primary key

				builder.Property(m => m.MajorCode).HasMaxLength(20); // Configure MajorCode with a maximum length of 20 characters
				builder.Property(m => m.Code).HasMaxLength(20); // Configure Code with a maximum length of 20 characters
				builder.Property(m => m.LocalLanguageCode).HasMaxLength(20); // Configure LocalLanguageCode with a maximum length of 20 characters
				 // Configure HasMinor

				// Configure foreign key relationship
			//	builder.HasOne(m => m.ServiceType)
			//		   .WithMany()
			//		   .HasForeignKey(m => m.ServiceTypeId)
			//		   .IsRequired();
			}
		}


	}
}

