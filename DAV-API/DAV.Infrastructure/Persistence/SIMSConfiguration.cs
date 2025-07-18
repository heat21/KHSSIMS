using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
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

            builder.ToTable("StudentBio");
        }
    }

    public class StudentRegistrationConfiguration : IEntityTypeConfiguration<StudentRegistration>
    {
        public void Configure(EntityTypeBuilder<StudentRegistration> builder)
        {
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

            builder.ToTable("StudentRegistration");
        }
    }

    public class StudentBioDocumentConfiguration : IEntityTypeConfiguration<StudentBioDocument>
    {
        public void Configure(EntityTypeBuilder<StudentBioDocument> builder)
        {
            builder.Property(n => n.FileName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.FilePath).IsRequired().HasMaxLength(50);
            builder.Property(n => n.StudentBioDocumentTypes).HasMaxLength(50);
            builder.Property(n => n.ContentType).HasMaxLength(50);
            builder.Property(n => n.FileSize).HasMaxLength(50);

            builder.ToTable("StudentBioDocument");
        }
    }

    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.Property(n => n.FirstName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.MiddleName).IsRequired().HasMaxLength(50);
            builder.Property(n => n.LastName).HasMaxLength(50);
            builder.Property(n => n.Address).HasMaxLength(50);
            builder.Property(n => n.DateOfBirth).HasMaxLength(50);
            builder.Property(n => n.PhoneNumber).HasMaxLength(50);
            builder.Property(n => n.Email).HasMaxLength(50);

            builder.ToTable("Teacher");
        }
    }

    public class TeacherCourseAssignConfiguration : IEntityTypeConfiguration<TeacherCourseAssign>
    {
      
            public void Configure(EntityTypeBuilder<TeacherCourseAssign> builder)
            {
                builder.ToTable("TeacherCourseAssign");

                builder.HasKey(t => t.TeacherCourseAssignId);

                builder.HasOne(t => t.Teacher)
                       .WithMany()
                       .HasForeignKey(t => t.TeacherId)
                       .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(t => t.Course)
                       .WithMany()
                       .HasForeignKey(t => t.CurriculumCourseId)
                       .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(t => t.Section)
                       .WithMany()
                       .HasForeignKey(t => t.SectionId)
                       .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(t => t.Semester)
                       .WithMany()
                       .HasForeignKey(t => t.SemesterId)
                       .OnDelete(DeleteBehavior.Restrict);

                // No relationship needed for enums — they are stored as ints by default
                builder.Property(t => t.GradeLevel)
                       .IsRequired()
                       .HasConversion<int>(); // Ensures enum is stored as int in DB
            }
        }

    }

    public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
    {
        public void Configure(EntityTypeBuilder<Assessment> builder)
        {
            builder.ToTable("Assessments");

            builder.HasKey(a => a.AssessmentId);

            builder.HasOne(a => a.TeacherCourse)
                   .WithMany()
                   .HasForeignKey(a => a.TeacherCourseAssignId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.AssessmentType)
                   .WithMany()
                   .HasForeignKey(a => a.AssessmentTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(a => a.DateGiven).IsRequired();

            builder.HasMany(a => a.Scores)
                   .WithOne(s => s.Assessment)
                   .HasForeignKey(s => s.AssessmentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class StudentAssessmentScoreConfiguration : IEntityTypeConfiguration<StudentAssessmentScore>
    {
        public void Configure(EntityTypeBuilder<StudentAssessmentScore> builder)
        {
            builder.HasKey(s => new { s.StudentBioId, s.AssessmentId });

            builder.HasOne(s => s.Student)
                .WithMany()
                .HasForeignKey(s => s.StudentBioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Assessment)
                .WithMany(a => a.Scores)
                .HasForeignKey(s => s.AssessmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(s => s.Score).IsRequired();

            builder.ToTable("StudentAssessmentScores");
        }
    }
