using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Models.Settings;
using DAV.Domain.Models.Settings;

namespace DAV.Infrastructure.Persistence
{
	public class SettingConfiguration
	{
		public class OwnerConfiguration : IEntityTypeConfiguration<Owner>
		{
			public void Configure(EntityTypeBuilder<Owner> builder)
			{
				builder.ToTable("Owners"); // Table name for the Owner entity

				builder.HasKey(o => o.OwnerId);
				//.HasName("PK_Owners"); // Set the primary key

				builder.Property(o => o.FristName); // Configure FirstName as required
				builder.Property(o => o.MiddleName); // Configure MiddleName
				builder.Property(o => o.LastName); // Configure LastName as required
				builder.Property(o => o.Gender); // Configure Gender as required
				builder.Property(o => o.HouseNumber); // Configure HouseNumber
				builder.Property(o => o.PhoneNumber); // Configure PhoneNumber as required
													  // builder.Property(o => o.OwnerType).IsRequired(); // Configure OwnerType as required
				builder.Property(o => o.OwnerId);
				builder.Property(o => o.LocalLanguageFristName);
				builder.Property(o => o.LocalLanguageMiddleName);
				builder.Property(o => o.LocalLanguageLastName);
				builder.Property(o => o.IsVerified);
				//public bool IsVerified { get; set; }

				// Configure relationships
				//builder.HasOne(o => o.Country)
				//      .WithMany(c=>c.Owners)
				//       .HasForeignKey(o => o.CountryId)
				//       .IsRequired();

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
				//builder.HasMany(o => o.VehicleOwnershipCertificates)
				//       .WithOne(voc => voc.Owner)                      
				//       .HasForeignKey(o => o.VehicleOwnershipCertificateId)
				//       .IsRequired()
				//       .OnDelete(DeleteBehavior.Restrict);
			}
		}
		public class CountryConfiguration : IEntityTypeConfiguration<Country>
		{
			public void Configure(EntityTypeBuilder<Country> builder)
			{
				builder.ToTable("Country"); // Table name for the Country entity

				builder.HasKey(c => c.CountryId); // Set the primary key

				builder.Property(c => c.CountryCode).HasMaxLength(10); // Configure CountryCode with a maximum length of 10 characters
				builder.Property(c => c.NationalityCode).HasMaxLength(10); // Configure NationalityCode with a maximum length of 10 characters
				builder.Property(c => c.CountryDescription).IsRequired().HasMaxLength(100); // Configure CountryDescription as required with a maximum length of 100 characters
				builder.Property(c => c.CountryLocalLanguageDescription).HasMaxLength(100); // Configure CountryLocalLanguageDescription with a maximum length of 100 characters
				builder.Property(c => c.NationalityDescription).HasMaxLength(100); // Configure NationalityDescription with a maximum length of 100 characters
				builder.Property(c => c.NationalityLocalLanguageDescription).HasMaxLength(100); // Configure NationalityLocalLanguageDescription with a maximum length of 100 characters
			}
		}
		public class KebeleConfiguration : IEntityTypeConfiguration<Kebele>
		{
			public void Configure(EntityTypeBuilder<Kebele> builder)
			{
				builder.ToTable("Kebele"); // Table name for the Kebele entity

				builder.HasKey(k => k.KebeleId); // Set the primary key

				builder.Property(k => k.KebeleCode).HasMaxLength(20); // Configure KebeleCode with a maximum length of 20 characters
				builder.Property(k => k.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(k => k.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters
			}
		}
		public class LetterRequestingRegistrationConfiguration : IEntityTypeConfiguration<LetterRequestingRegistration>
		{
			public void Configure(EntityTypeBuilder<LetterRequestingRegistration> builder)
			{
				builder.ToTable("LetterRequestingRegistration"); // Table name for the LetterRequestingRegistration entity

				builder.HasKey(lr => lr.LetterRequestingRegistrationId); // Set the primary key

				builder.Property(lr => lr.Code).HasMaxLength(20); // Configure Code with a maximum length of 20 characters
				builder.Property(lr => lr.Description).IsRequired(); // Configure Description as required
				builder.Property(lr => lr.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters
																					   //builder.HasMany(lr => lr.LetterTemplates)
																					   //               .WithOne(l => l.LetterRequestingRegistration)
																					   //               .HasForeignKey(l => l.LetterRequestingRegistrationId)
																					   //               .IsRequired();
			}
		}
		public class LetterTemplatesConfiguration : IEntityTypeConfiguration<LetterTemplates>
		{
			public void Configure(EntityTypeBuilder<LetterTemplates> builder)
			{
				builder.ToTable("LetterTemplates"); // Table name for the LetterTemplates entity

				builder.HasKey(l => l.LetterTemplatesId); // Set the primary key

				builder.Property(l => l.ArticleOne).HasMaxLength(1000); // Configure ArticleOne with a maximum length of 1000 characters
				builder.Property(l => l.ArticleTwo).HasMaxLength(1000); // Configure ArticleTwo with a maximum length of 1000 characters
				builder.Property(l => l.ArticleThree).HasMaxLength(1000); // Configure ArticleThree with a maximum length of 1000 characters
				builder.Property(l => l.ArticleFour).HasMaxLength(1000); // Configure ArticleFour with a maximum length of 1000 characters
				builder.Property(l => l.ArticleFive).HasMaxLength(1000); // Configure ArticleFive with a maximum length of 1000 characters
				builder.Property(l => l.ArticleSix).HasMaxLength(1000); // Configure ArticleSix with a maximum length of 1000 characters
				builder.Property(l => l.ArticleSeven).HasMaxLength(1000);

				// Configure navigation properties
				//builder.HasOne(l => l.LetterType)
				//       .WithOne(l=>l.LetterTemplate)
				//       .HasForeignKey<LetterTemplates>(l => l.LetterTypeId)
				//       .IsRequired();


			}
		}
		public class LetterTypeConfiguration : IEntityTypeConfiguration<LetterType>
		{
			public void Configure(EntityTypeBuilder<LetterType> builder)
			{
				builder.ToTable("LetterType"); // Table name for the LetterType entity

				builder.HasKey(l => l.LetterTypeId); // Set the primary key

				builder.Property(l => l.LetterTypeCode).HasMaxLength(20); // Configure LetterTypeCode with a maximum length of 20 characters
				builder.Property(l => l.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(l => l.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters
			}
		}
		public class LetterHeaderConfiguration : IEntityTypeConfiguration<LetterHeader>
		{
			public void Configure(EntityTypeBuilder<LetterHeader> builder)
			{
				builder.ToTable("LetterHeader"); // Table name for the LetterType entity

				builder.HasKey(l => l.LetterHeaderId); // Set the primary key

				builder.Property(l => l.Title);
				builder.Property(l => l.LocalLanguageTitle);
				builder.Property(l => l.PhysicalAddress);
				builder.Property(l => l.Title);
				builder.Property(l => l.ZipCode);
				builder.Property(l => l.Fax);
				builder.Property(l => l.EmailAddress);
				builder.Property(l => l.PhoneNumber);
				builder.Property(l => l.WebsiteUrl);
			}
		}
		public class PaymentOrderTypeConfiguration : IEntityTypeConfiguration<PaymentOrderType>
		{
			public void Configure(EntityTypeBuilder<PaymentOrderType> builder)
			{
				builder.ToTable("PaymentOrderType"); // Table name for the Region entity

				builder.HasKey(r => r.PaymentOrderTypeId); // Set the primary key

				builder.Property(r => r.Code).HasMaxLength(10); // Configure Code with a maximum length of 10 characters
				builder.Property(r => r.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(r => r.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters
				builder.Property(r => r.Amount).HasPrecision(18, 2);
			}
		}
		public class PaymentOrderConfiguration : IEntityTypeConfiguration<PaymentOrder>
		{
			public void Configure(EntityTypeBuilder<PaymentOrder> builder)
			{
				builder.ToTable("PaymentOrder");

				builder.HasKey(p => p.PaymentOrderId); 

				builder.Property(p => p.Amount)
					.HasPrecision(18, 2)
					.IsRequired();
				builder.Property(p => p.PaymentReference)
					.IsRequired()
					.HasMaxLength(100);
				builder.Property(p => p.IsPaid)
					.IsRequired();
				//builder.Property(p => p.Date)
				//	.HasDefaultValue(DateTime.Now);

				//builder.HasMany(p => p.PaymentOrderTypes)
				//               .WithOne(r=>r.PaymentOrder)
				//               .HasForeignKey(p => p.PaymentOrderId)
				//               .IsRequired();

				// Index for PaymentReference for faster lookup
				builder.Property(p => p.PaymentReference);

				builder.HasOne(p => p.PaymentOrderType)
					.WithMany(pt => pt.PaymentOrders)
					.OnDelete(DeleteBehavior.Restrict);
			}
		}
		public class PaymentOrderDetailConfiguration : IEntityTypeConfiguration<PaymentOrderDetail>
		{
			public void Configure(EntityTypeBuilder<PaymentOrderDetail> builder)
			{
				builder.ToTable("PaymentOrderDetail");

				builder.HasKey(p => p.PaymentOrderDetailId);

				builder.Property(p => p.Amount)
					.HasPrecision(18, 2)
					.IsRequired();
			}
		}
		public class RegionConfiguration : IEntityTypeConfiguration<Region>
		{
			public void Configure(EntityTypeBuilder<Region> builder)
			{
				builder.ToTable("Region"); // Table name for the Region entity

				builder.HasKey(r => r.RegionId); // Set the primary key

				builder.Property(r => r.Code).HasMaxLength(10); // Configure Code with a maximum length of 10 characters
				builder.Property(r => r.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(r => r.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters
			}
		}
		public class WeredaConfiguration : IEntityTypeConfiguration<Wereda>
		{
			public void Configure(EntityTypeBuilder<Wereda> builder)
			{
				builder.ToTable("Wereda"); // Table name for the Wereda entity

				builder.HasKey(w => w.WeredaId); // Set the primary key

				builder.Property(w => w.WeredaCode).HasMaxLength(20); // Configure WeredaCode with a maximum length of 20 characters
				builder.Property(w => w.Description).IsRequired().HasMaxLength(100); // Configure Description as required with a maximum length of 100 characters
				builder.Property(w => w.LocalLanguageDescription).HasMaxLength(100); // Configure LocalLanguageDescription with a maximum length of 100 characters
			}
		}
		public class ZoneConfiguration : IEntityTypeConfiguration<Zone>
		{
			public void Configure(EntityTypeBuilder<Zone> builder)
			{
				builder.ToTable("Zone");

				builder.HasKey(z => z.ZoneId);
				//.HasName("[PK_Zone]");

				builder.Property(z => z.ZoneCode).HasMaxLength(20);
				builder.Property(z => z.Description).IsRequired().HasMaxLength(100);
				builder.Property(z => z.LocalLanguageDescription).HasMaxLength(100);
			}

		}
		public class EducationLevelConfiguration : IEntityTypeConfiguration<EducationLevel>
		{
			public void Configure(EntityTypeBuilder<EducationLevel> builder)
			{
				builder.ToTable("EducationLevel");

				builder.Property(z => z.EducationLevelId).HasMaxLength(20);
				//.HasName("[PK_Zone]");

				builder.Property(z => z.Name).HasMaxLength(20);
				builder.Property(z => z.Index).HasMaxLength(20);
				// Applying a unique constraint on the Index property
				builder.HasIndex(z => z.Index)
					.IsUnique(); // Ensures the Index is unique across records
				;
			}

		}
	}
}