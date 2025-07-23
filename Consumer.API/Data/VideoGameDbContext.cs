using System.Runtime.CompilerServices;
using Consumer.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Consumer.API.Data;

public class VideoGameDbContext(DbContextOptions<VideoGameDbContext> options) : DbContext(options)
{
    public DbSet<VideoGame> VideoGames => Set<VideoGame>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<VideoGame>(entity =>
        {
            entity.ToTable("VideoGames");

            entity.HasKey(v => v.Id);

            entity.Property(v => v.Id)
                .ValueGeneratedOnAdd();

            entity.Property(v => v.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(v => v.Genre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(v => v.Price)
                .IsRequired();

            entity.Property(v => v.IsPurchasable)
                .HasDefaultValue(true);
        });
    }
}