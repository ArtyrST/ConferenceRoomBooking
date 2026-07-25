using ConferenceRoomBooking.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConferenceRoomBooking.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomService> RoomServices => Set<RoomService>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingService> BookingServices => Set<BookingService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.Property(x => x.HourlyRate).HasPrecision(12, 2);
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<RoomService>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Price).HasPrecision(12, 2);
            entity.HasIndex(x => new { x.RoomId, x.Name }).IsUnique();
            entity.HasOne(x => x.Room).WithMany(x => x.Services).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.RoomCost).HasPrecision(12, 2);
            entity.Property(x => x.ServicesCost).HasPrecision(12, 2);
            entity.Property(x => x.TotalCost).HasPrecision(12, 2);
            entity.HasIndex(x => new { x.RoomId, x.StartsAt, x.EndsAt });
            entity.HasOne(x => x.Room).WithMany(x => x.Bookings).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<BookingService>(entity =>
        {
            entity.HasKey(x => new { x.BookingId, x.RoomServiceId });
            entity.Property(x => x.ServiceName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.Price).HasPrecision(12, 2);
            entity.HasOne(x => x.Booking).WithMany(x => x.Services).HasForeignKey(x => x.BookingId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.RoomService).WithMany().HasForeignKey(x => x.RoomServiceId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
