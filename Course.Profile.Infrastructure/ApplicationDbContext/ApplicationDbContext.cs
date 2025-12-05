using System.Security.Claims;
using Course.Profile.Infrastructure.AppDbContext.Configurations;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Course.Profile.Infrastructure.AppDbContext;
using Profile = Domain.Models.Profile;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IServiceProvider serviceProvider) // TODO. Change to session wrapper
    : DbContext(options)
{
    private readonly IHttpContextAccessor  _httpContextAccessor = serviceProvider.GetService<IHttpContextAccessor>();
    
    public DbSet<Profile> Profiles { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Remark. Suppress EF Core 9 pending changes warning.
        optionsBuilder.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigureModelKeyGenerationStrategy(modelBuilder);
        
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }

    public override int SaveChanges()
    {
        SetAuditFields();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetAuditFields();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void SetAuditFields()
    {
        var entries = ChangeTracker.Entries<AuditFields>();
        foreach (var entry in entries)
        {
            var af =  entry.Entity;
            switch (entry.State)
            {
                case EntityState.Added:
                    af.CreatedAt = DateTime.UtcNow;
                    af.CreatedBy = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    break;
                case EntityState.Modified:
                    af.UpdatedAt = DateTime.UtcNow;
                    af.UpdatedBy = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    break;
            }
        }
    }

    private void ConfigureModelKeyGenerationStrategy(ModelBuilder modelBuilder)
    {
        foreach (var mutableEntityType in modelBuilder.Model.GetEntityTypes())
        {
            var entityType = mutableEntityType.ClrType;
            var baseType = entityType.BaseType;
            
            if (baseType is null || !baseType.IsGenericType || baseType.GetGenericTypeDefinition() != typeof(Entity<>))
                continue;
            
            var entityKeyType = baseType.GetGenericArguments()[0];
            var entityKeyProperty = mutableEntityType.FindProperty("Id");
            if (entityKeyProperty is null) continue;
            
            if (entityKeyType == typeof(int))
                entityKeyProperty.SetValueGenerationStrategy(SqlServerValueGenerationStrategy.IdentityColumn);
            if (entityKeyType == typeof(Guid))
                entityKeyProperty.ValueGenerated = ValueGenerated.OnAdd;
            if (entityKeyType == typeof(string))
                entityKeyProperty.SetDefaultValueSql("NEWID()");
        }
    }
}