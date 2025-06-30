using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using DAV.Domain.Models.Auth;

namespace DAV.Infrastructure.Persistence
{

    public class UserEntityConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(vr => vr.UserName).IsRequired().HasMaxLength(100);

            builder.HasKey(vr => vr.UserId);

            builder.HasMany(vr => vr.Roles)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
           
            builder.ToTable("Users");
        }
    }
    public class RoleEntityConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.Property(vr => vr.Name).IsRequired().HasMaxLength(255);

            builder.HasKey(vr => vr.RoleId);

            builder.HasMany(vr => vr.Users)
                .WithOne(o => o.Role)
                .HasForeignKey(o => o.RoleId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);
           
            builder.ToTable("Roles");
        }
    }
    public class UserRoleEntityConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.Property(vr => vr.RoleId).IsRequired();

            builder.HasKey(vr => new {vr.UserId, vr.RoleId});
           
            builder.ToTable("UserRoles");
        }
    }
}

