
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAV.Domain.Models.SIMS.StudentBio;
using DAV.Domain.Models.SIMS.StudentBioInfo;
using DAV.Domain.Models.SIMS.StudentRegistration;
using DAV.Domain.Models.SIMS.Assessment;
using DAV.Domain.Models.Settings;

namespace DAV.Infrastructure.Persistence
{

    public class StudentBioConfiguration : IEntityTypeConfiguration<StudentBio>
    {
        public void Configure(EntityTypeBuilder<StudentBio> builder)
        {
            // Configure properties
            builder.Property(n => n.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.MiddleName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.LastName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.BirthDate).IsRequired().HasMaxLength(50);
            builder.Property(n => n.PhoneNumber).IsRequired().HasMaxLength(50);
            builder.Property(n => n.Photo).HasMaxLength(50);
            builder.Property(n => n.Gender).HasMaxLength(50);
            builder.Property(n => n.GuardianName).HasMaxLength(50);
            builder.Property(n => n.GuardianContact).HasMaxLength(50);
            builder.Property(n => n.GuardianAdress).HasMaxLength(50);
            builder.Property(n => n.EconomicStatuses).HasMaxLength(50);
            //
            //	builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired().OnDelete(DeleteBehavior.Restrict);
            builder.ToTable("StudentBio");
        }



    }
    public class StudentRegistrationConfiguration : IEntityTypeConfiguration<StudentRegistration>
    {
        public void Configure(EntityTypeBuilder<StudentRegistration> builder)
        {
            // Configure properties
            builder.Property(n => n.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.MiddleName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.LastName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.BirthDate).IsRequired().HasMaxLength(50);
            builder.Property(n => n.PhoneNumber).IsRequired().HasMaxLength(50);
            builder.Property(n => n.AcadamicYear).IsRequired().HasMaxLength(50);
            builder.Property(n => n.Gender).HasMaxLength(50);
            builder.Property(n => n.GuardianName).HasMaxLength(50);
            builder.Property(n => n.GuardianContact).HasMaxLength(50);
            builder.Property(n => n.GuardianAdress).HasMaxLength(50);
            builder.Property(n => n.EconomicStatuses).HasMaxLength(50);
            //
            //	builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired().OnDelete(DeleteBehavior.Restrict);
            builder.ToTable("StudentRegistration");
        }



    }
    public class StudentBioDocumentConfiguration : IEntityTypeConfiguration<StudentBioDocument>
    {
        public void Configure(EntityTypeBuilder<StudentBioDocument> builder)
        {
            // Configure properties
            builder.Property(n => n.FileName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.FilePath).IsRequired().HasMaxLength(50);
            builder.Property(n => n.StudentBioDocumentTypes).HasMaxLength(50);
            builder.Property(n => n.ContentType).HasMaxLength(50);
            builder.Property(n => n.FileSize).HasMaxLength(50);

            //
            //	builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired().OnDelete(DeleteBehavior.Restrict);
            builder.ToTable("StudentBioDocument");
        }
        public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
        {
            public void Configure(EntityTypeBuilder<Teacher> builder)
            {
                // Configure properties
                builder.Property(n => n.FirstName).IsRequired().HasMaxLength(50);
                builder.Property(n => n.MiddleName).IsRequired().HasMaxLength(50);
                builder.Property(n => n.LastName).HasMaxLength(50);
                builder.Property(n => n.Address).HasMaxLength(50);
                builder.Property(n => n.DateOfBirth).HasMaxLength(50);
                builder.Property(n => n.PhoneNumber).HasMaxLength(50);
                builder.Property(n => n.Email).HasMaxLength(50);

                //
                //	builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired().OnDelete(DeleteBehavior.Restrict);
                builder.ToTable("Teacher");
            }
            public class TeacherCourseAssignConfiguration : IEntityTypeConfiguration<TeacherCourseAssign>
            {
                public void Configure(EntityTypeBuilder<TeacherCourseAssign> builder)
                {
                    // Configure properties
                    builder.Property(n => n.TeacherId).IsRequired().HasMaxLength(50);
                    builder.Property(n => n.CurriculumCourseId).IsRequired().HasMaxLength(50);



                    //
                    //	builder.HasOne(p => p.Applicant).WithMany().HasForeignKey(p => p.ApplicantId).IsRequired().OnDelete(DeleteBehavior.Restrict);
                    builder.ToTable("TeacherCourseAssign");
                }

                public class StudentAssessmentScoreConfiguration : IEntityTypeConfiguration<StudentAssessmentScore>
                {
                    public void Configure(EntityTypeBuilder<StudentAssessmentScore> builder)
                    {
                        // Composite primary key
                        builder.HasKey(s => new { s.StudentBioId, s.AssessmentId });

                        // Relationships
                        builder.HasOne(s => s.Student)
                            .WithMany()
                            .HasForeignKey(s => s.StudentBioId)
                            .OnDelete(DeleteBehavior.Restrict);

                        builder.HasOne(s => s.Assessment)
                            .WithMany()
                            .HasForeignKey(s => s.AssessmentId)
                            .OnDelete(DeleteBehavior.Restrict);

                        // Table name (optional)
                        builder.ToTable("StudentAssessmentScores");

                        // Score field config
                        builder.Property(s => s.Score).IsRequired();
                        builder.HasOne(s => s.Assessment)
               .WithMany(a => a.Scores)
               .HasForeignKey(s => s.AssessmentId);

                    }

                }
                public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
                {
                    public void Configure(EntityTypeBuilder<Assessment> builder)
                    {
                        // Table name (optional customization)
                        builder.ToTable("Assessments");

                        // Primary key
                        builder.HasKey(a => a.AssessmentId);

                        // Foreign key: Course
                        builder.HasOne(a => a.TeacherCourse)
                               .WithMany()
                               .HasForeignKey(a => a.TeacherCourseAssignId)
                               .OnDelete(DeleteBehavior.Restrict); // Or Cascade, depending on your needs

                        // Foreign key: AssessmentType
                        builder.HasOne(a => a.AssessmentType)
                               .WithMany()
                               .HasForeignKey(a => a.AssessmentTypeId)
                               .OnDelete(DeleteBehavior.Restrict);

                        // Required field: DateGiven
                        builder.Property(a => a.DateGiven)
                               .IsRequired();

                        // Relationship: Assessment has many Scores
                        builder.HasMany(a => a.Scores)
                               .WithOne(s => s.Assessment)
                               .HasForeignKey(s => s.AssessmentId)
                               .OnDelete(DeleteBehavior.Cascade); // Delete scores if assessment is deleted
                    }
                }
            }
        }
    }
}