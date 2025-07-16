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
using Microsoft.EntityFrameworkCore.Metadata;
using DAV.Domain.Models.Settings;

namespace DAV.Infrastructure.Persistence
{
    public class VMSConfiguration
	{
        // StudentCourseRegistrationConfiguration.cs

        public class ClassConfig : IEntityTypeConfiguration<Class>
        {
            public void Configure(EntityTypeBuilder<Class> builder)
            {
                builder.ToTable("Classes");

                builder.HasKey(c => c.Id);
                builder.Property(c => c.Id).ValueGeneratedOnAdd();

                builder.Property(c => c.GradeLevel)
                    .IsRequired()
                    .HasConversion<string>();

                builder.Property(c => c.Name)
                    .IsRequired()
                    .HasMaxLength(50);

                builder.Property(c => c.Code)
                    .HasMaxLength(10);

                // Navigation properties
                builder.HasMany(c => c.Sections)
                    .WithOne(s => s.Class)
                    .HasForeignKey(s => s.ClassId)
                    .OnDelete(DeleteBehavior.Restrict);

                //builder.HasMany(c => c.CurriculumCourses)
                //    .WithOne(cc => cc.Class)
                //    .HasForeignKey(cc => cc.ClassId)
                //    .OnDelete(DeleteBehavior.Cascade);
            }
        }

        public class SectionConfig : IEntityTypeConfiguration<Section>
        {
            public void Configure(EntityTypeBuilder<Section> builder)
            {
                builder.ToTable("Sections");

                builder.HasKey(s => s.Id);
                builder.Property(s => s.Id).ValueGeneratedOnAdd();

                builder.Property(s => s.Name)
                    .IsRequired()
                    .HasMaxLength(10);

                builder.Property(s => s.Capacity)
                    .HasDefaultValue(30);

                // Relationships
                builder.HasOne(s => s.Class)
                    .WithMany(c => c.Sections)
                    .HasForeignKey(s => s.ClassId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(s => s.Semester)
                    .WithMany()
                    .HasForeignKey(s => s.SemesterId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Navigation properties
                builder.HasMany(s => s.StudentSections)
                    .WithOne(ss => ss.Section)
                    .HasForeignKey(ss => ss.SectionId)
                    .OnDelete(DeleteBehavior.Cascade);

                //builder.HasMany(s => s.Schedules)
                //    .WithOne(cs => cs.Section)
                //    .HasForeignKey(cs => cs.SectionId)
                //    .OnDelete(DeleteBehavior.Cascade);
            }
        }

        public class StudentSectionConfig : IEntityTypeConfiguration<StudentSection>
        {
            public void Configure(EntityTypeBuilder<StudentSection> builder)
            {
                builder.ToTable("StudentSections");

                builder.HasKey(ss => ss.Id);
                builder.Property(ss => ss.Id).ValueGeneratedOnAdd();

                builder.Property(ss => ss.EnrollmentDate)
                    .HasDefaultValueSql("GETUTCDATE()");

                builder.Property(ss => ss.Status)
                    .HasMaxLength(20)
                    .HasDefaultValue("Active");

                // Relationships
                builder.HasOne(ss => ss.StudentBio)
                    .WithMany()
                    .HasForeignKey(ss => ss.StudentBioId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(ss => ss.Section)
                    .WithMany(s => s.StudentSections)
                    .HasForeignKey(ss => ss.SectionId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Navigation properties
                builder.HasMany(ss => ss.CourseRegistrations)
                    .WithOne(scr => scr.StudentSection)
                    .HasForeignKey(scr => scr.StudentSectionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Index for performance
                builder.HasIndex(ss => new { ss.StudentBioId, ss.SectionId })
                    .IsUnique()
                    .HasFilter("[Status] = 'Active'");
            }
        }
        public class StudentCourseRegistrationConfig: IEntityTypeConfiguration<StudentCourseRegistration>
        {
            public void Configure(EntityTypeBuilder<StudentCourseRegistration> builder)
            {
                builder.HasKey(r => r.Id);

                builder.Property(r => r.Status)
                    .HasMaxLength(20)
                    .HasDefaultValue("Pending");

                builder.Property(r => r.RegistrationDate)
                    .HasDefaultValueSql("GETUTCDATE()");

                // Relationships
                builder.HasOne(r => r.StudentBio)
                    .WithMany(s => s.Registrations)
                    .HasForeignKey(r => r.StudentBioId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(r => r.CurriculumCourse)
                    .WithMany()
                    .HasForeignKey(r => r.CurriculumCourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(r => r.Semester)
                    .WithMany()
                    .HasForeignKey(r => r.SemesterId)
                    .OnDelete(DeleteBehavior.Restrict);
            }
        }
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

    }
}

