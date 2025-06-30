using DAV.Domain.Models.GMS;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DAV.Domain.Models.VMS.VehicleRegistration;

namespace DAV.Infrastructure.Persistence
{
    public class GMSConfiguration
    {
        public class InspectionInstitutionRegistrationConfiguration : IEntityTypeConfiguration<InspectionInstitutionRegistration>
        {
            public void Configure(EntityTypeBuilder<InspectionInstitutionRegistration> builder)
            {
                builder.ToTable("InspectionInstitution"); // Table name for the InspectionInstitutionRegistration entity

                builder.HasKey(i => i.InspectionInstitutionRegistrationId); // Set the primary key

                builder.Property(i => i.InspectionInstitutionName).IsRequired().HasMaxLength(100); 
                //builder.Property(i => i.POBox).HasMaxLength(20); 
                //builder.Property(i => i.Website).IsRequired().HasMaxLength(100); 
                //builder.Property(i => i.EmailAddress).IsRequired().HasMaxLength(100); 
                //builder.Property(i => i.PhoneNumber1).IsRequired().HasMaxLength(20); 
                //builder.Property(i => i.SecondaryPhoneNumber).HasMaxLength(20); 
                //builder.Property(i => i.Fax).IsRequired().HasMaxLength(20); 
                //builder.Property(i => i.BrandName).HasMaxLength(100); 
                //builder.Property(i => i.TinNo).IsRequired().HasMaxLength(20); 
                //builder.Property(i => i.Remark).HasMaxLength(500);
                // Configure Note with a maximum length of 500 characters
            }
        }
        public class GarageFileAttachmentConfiguration : IEntityTypeConfiguration<GarageFileAttachment>
        {
            public void Configure(EntityTypeBuilder<GarageFileAttachment> builder)
            {
                // Configure properties
                builder.HasKey(fa => fa.GarageFileAttachmentId);
                builder.Property(fa => fa.FilePath).IsRequired();
                builder.Property(fa => fa.FileName).IsRequired();
                builder.Property(fa => fa.FileSize);
                builder.Property(fa => fa.ContentType);
            }
        }
        public class InspectorTechnicianRegistrationConfiguration : IEntityTypeConfiguration<InspectorTechnicianRegistration>
        {
            public void Configure(EntityTypeBuilder<InspectorTechnicianRegistration> builder)
            {
                builder.ToTable("InspectorTechnicianRegistrations"); // Table name for the InspectorTechnicianRegistration entity

                builder.HasKey(i => i.InspectorTechnicianRegistrationId); // Set the primary key

                builder.Property(i => i.InspectorTechnicianRegistrationCode).IsRequired(); // Configure InspectorTechnicianRegistrationCode as required
                builder.Property(i => i.FristName).IsRequired(); // Configure FristName as required
                builder.Property(i => i.MiddleName); // Configure MiddleName
                builder.Property(i => i.LastName).IsRequired(); // Configure LastName as required
                //builder.Property(i => i.UserName); // Configure UserName
                builder.Property(i => i.Gender).IsRequired(); // Configure Gender as required
                builder.Property(i => i.HouseNumber); // Configure HouseNumber
                builder.Property(i => i.PhoneNumber).IsRequired(); // Configure PhoneNumber as required
                builder.Property(i => i.Remark); // Configure Remark

                // Configure relationships
                //builder.HasOne(i => i.Country)
                //       .WithMany()
                //       .HasForeignKey(i => i.CountryId)
                //       .IsRequired();

                //builder.HasOne(i => i.Region)
                //       .WithMany()
                //       .HasForeignKey(i => i.RegionId)
                //       .IsRequired();

                //builder.HasOne(i => i.Zone)
                //       .WithMany()
                //       .HasForeignKey(i => i.ZoneId)
                //       .IsRequired();

                //builder.HasOne(i => i.Wereda)
                //       .WithMany()
                //       .HasForeignKey(i => i.WeredaId)
                //       .IsRequired();

                //builder.HasOne(i => i.Kebele)
                //       .WithMany()
                //       .HasForeignKey(i => i.KebeleId)
                //       .IsRequired();

                //builder.HasOne(i => i.InspectionInstitutionRegistration)
                //       .WithMany()
                //       .HasForeignKey(i => i.InspectionInstitutionRegistrationId)
                //       .IsRequired();
            }
        }
        public class TrainingCenterRegistrationConfiguration : IEntityTypeConfiguration<TrainingCenterRegistration>
        {
            public void Configure(EntityTypeBuilder<TrainingCenterRegistration> builder)
            {
                builder.ToTable("InspectionInstitution"); // Table name for the InspectionInstitutionRegistration entity

                builder.HasKey(i => i.TrainingCenterRegistrationId); // Set the primary key

                builder.Property(i => i.TrainingCenterName).IsRequired().HasMaxLength(100);
                builder.Property(i => i.LocalLanguageTrainingCenterName).HasMaxLength(50);
                builder.Property(i => i.POBox).HasMaxLength(20);
                builder.Property(i => i.Website).IsRequired().HasMaxLength(100);
                builder.Property(i => i.EmailAddress).IsRequired().HasMaxLength(100);
                builder.Property(i => i.PhoneNumber1).IsRequired().HasMaxLength(20);
                builder.Property(i => i.SecondaryPhoneNumber).HasMaxLength(20);
                builder.Property(i => i.Fax).IsRequired().HasMaxLength(20);
                builder.Property(i => i.BrandName).HasMaxLength(100);
                builder.Property(i => i.TinNo).IsRequired().HasMaxLength(20);
                builder.Property(i => i.Remark).HasMaxLength(500); // Configure Note with a maximum length of 500 characters
            }
        }
    }
}

