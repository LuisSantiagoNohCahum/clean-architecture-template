namespace Course.Profile.Infrastructure.AppDbContext.Configurations;

using Profile = Domain.Models.Profile;

internal sealed class UserConfiguration: IEntityTypeConfiguration<User>
{
    // Remark. Unidirectional and Bidirectional relation ef core
    // Unidirectional. When the entity with the foreign key configure the single relation but the primary key model not contain a reference to the relational model. The unidirectional is applied when the With... method is called withoud arguments
    // Unidirectional Example: RefreshTokens(UserId, User) [builder.HasOne(User).WithMany().ForeignKey(UserId)] -> User(Id)
    // Bidirectional Example: RefreshTokens(UserId, User) -> User(ICollection<RefreshToken>) [ builder.HasMany(u => u.RefreshTokens).WithOne(p => p.User).HasForeignKey(p => p.UserId).HasPrincipalKey(u => u.Id)]
    // Apply the same way in vicerversa case.

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<Profile>(p => p.UserId)
            .IsRequired();

        // Remark. Set as UNIQUE validation to avoid duplicate emails in database.
        builder
            .HasIndex(p => p.Email)
            .IsUnique();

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