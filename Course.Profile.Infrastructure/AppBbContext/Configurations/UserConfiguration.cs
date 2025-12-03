namespace Course.Profile.Infrastructure.AppBbContext.Configurations;

using Course.Profile.Application.Helpers;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Profile = Course.Profile.Domain.Models.Profile;

public class UserConfiguration: IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<Profile>(p => p.UserId)
            .IsRequired();
        
        // Remark. Set as UNIQUE validation to avoid duplicate emails in database.
        builder
            .Property(u => u.Email)
            .IsRequired();

        // Remark. For Seeds - EfCore use the key id for find if this user exist before insert.
        builder.HasData(
            new User 
            {
                Id = 1,
                Name = "Santiago Noh",
                Email = "luisnc@gmail.com",
                Password = PasswordHasher.HashPassword("rootx"),
                EnableTwoFactorAuth = false,
                IsActive = true,
                CreatedAt = new DateTime(2025, 12, 03, 0, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2025, 12, 03, 0, 0, 0, DateTimeKind.Utc)
            });
    }
}