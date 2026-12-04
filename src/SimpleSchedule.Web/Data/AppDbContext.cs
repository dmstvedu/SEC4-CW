using Microsoft.EntityFrameworkCore;
using SimpleSchedule.Web.Models;

namespace SimpleSchedule.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Tag> Tags => Set<Tag>();

    public DbSet<ScheduleSlot> Slots => Set<ScheduleSlot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(60);
            entity.Property(t => t.HexColor).IsRequired().HasMaxLength(7);
            entity.HasIndex(t => t.Title).IsUnique();
        });

        modelBuilder.Entity<ScheduleSlot>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Activity).IsRequired().HasMaxLength(120);
            entity.HasOne(s => s.Tag)
                .WithMany(t => t.Slots)
                .HasForeignKey(s => s.TagId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
