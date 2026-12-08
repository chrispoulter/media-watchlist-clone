using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediaWatchlist.Data.WatchlistItems;

public class WatchlistItemConfiguration : IEntityTypeConfiguration<WatchlistItem>
{
    public void Configure(EntityTypeBuilder<WatchlistItem> builder)
    {
        builder.HasKey(w => w.Id);

        builder.Property(w => w.ProviderId).HasMaxLength(100).IsRequired();
        builder.Property(w => w.MediaType).HasConversion<string>().HasMaxLength(20);
        builder.Property(w => w.Title).HasMaxLength(500).IsRequired();
        builder.Property(w => w.PosterUrl).HasMaxLength(2048);
        builder.Property(w => w.Overview).HasMaxLength(5000);
        builder.Property(w => w.AddedAt).HasDefaultValueSql("now()").ValueGeneratedOnAdd();

        builder
            .HasOne(w => w.User)
            .WithMany()
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(w => new
            {
                w.UserId,
                w.ProviderId,
                w.MediaType,
            })
            .IsUnique();
        builder.HasIndex(w => new { w.UserId, w.Position });
    }
}
