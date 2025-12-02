namespace Course.Profile.Infrastructure.AppBbContext.Configurations;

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
        
        builder.HasData(
            new User 
            {
                Id = 1, // EfCore use the key id for find if this user exist before insert.
                Name = "Santiago Noh",
                Email = "luisnc@gmail.com",
                Password = "encrypt_password",
                EnableTwoFactorAuth = false,
                IsActive = true,
            });
    }
}