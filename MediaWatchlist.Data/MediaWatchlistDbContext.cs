using System.Reflection;
using MediaWatchlist.Data.Channels;
using MediaWatchlist.Data.Competitions;
using MediaWatchlist.Data.Fixtures;
using MediaWatchlist.Data.Schedule;
using MediaWatchlist.Data.Teams;
using MediaWatchlist.Data.Users;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediaWatchlist.Data;

public class MediaWatchlistDbContext(DbContextOptions<MediaWatchlistDbContext> options)
    : IdentityDbContext<User, IdentityRole<Guid>, Guid>(options),
        IDataProtectionKeyContext
{
    public virtual DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

    public virtual DbSet<Channel> Channels { get; set; }

    public virtual DbSet<Competition> Competitions { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<Fixture> Fixtures { get; set; }

    public virtual DbSet<UserFixture> UserFixtures { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
