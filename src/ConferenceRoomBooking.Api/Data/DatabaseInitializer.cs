using ConferenceRoomBooking.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConferenceRoomBooking.Api.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        if (await db.Rooms.AnyAsync()) return;

        db.Rooms.AddRange(
            CreateRoom("Зал А", 50, 2000m),
            CreateRoom("Зал B", 100, 3500m),
            CreateRoom("Зал C", 30, 1500m));

        await db.SaveChangesAsync();
    }

    private static Room CreateRoom(string name, int capacity, decimal hourlyRate) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Capacity = capacity,
        HourlyRate = hourlyRate,
        Services =
        [
            new RoomService { Id = Guid.NewGuid(), Name = "Проєктор", Price = 500m },
            new RoomService { Id = Guid.NewGuid(), Name = "Wi-Fi", Price = 300m },
            new RoomService { Id = Guid.NewGuid(), Name = "Звук", Price = 700m }
        ]
    };
}
