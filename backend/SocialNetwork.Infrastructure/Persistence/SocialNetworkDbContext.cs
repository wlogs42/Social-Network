using Microsoft.EntityFrameworkCore;
using SocialNetwork.Application.Abstractions;
using SocialNetwork.Domain.Users;
using SocialNetwork.Infrastructure.Persistence.Converters;

namespace SocialNetwork.Infrastructure.Persistence;

public sealed class SocialNetworkDbContext(DbContextOptions<SocialNetworkDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<User> Users => Set<User>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SocialNetworkDbContext).Assembly);
    }
}
