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
        builder.HasData(
            new User 
            {
                Id = 1,
                
            });
    }
}