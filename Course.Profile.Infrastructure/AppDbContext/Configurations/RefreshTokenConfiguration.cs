namespace Course.Profile.Infrastructure.AppDbContext.Configurations;

internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder
            .HasIndex(rt => rt.Token)
            .IsUnique();

        builder
            .HasOne(rt => rt.User)
            .WithMany()
            .HasForeignKey(rt => rt.UserId);

        // Remark. Configure the auto includes here.
        // - For repository and clean architecture pattern to avoid add EFCore references to application layer.
        // - Other way is create a new method in target repo interface for example GetUserWithIncludesAsync.
        builder.Navigation(rt => rt.User)
            .AutoInclude();

        builder
            .Property(rt => rt.Token)
            .HasMaxLength(250)
            .IsRequired();
    }
}

