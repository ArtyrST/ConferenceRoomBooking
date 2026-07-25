using ConferenceRoomBooking.Api.Services;

namespace ConferenceRoomBooking.Tests;

public sealed class PricingServiceTests
{
    private readonly PricingService _service = new();
    private static readonly TimeSpan Offset = TimeSpan.FromHours(3);

    [Fact]
    public void StandardHours_UseBaseRate()
    {
        var result = _service.Calculate(At(10), At(11), 2000m);
        Assert.Equal(2000m, result.Total);
    }

    [Fact]
    public void MorningHours_ApplyTenPercentDiscount()
    {
        var result = _service.Calculate(At(7), At(9), 2000m);
        Assert.Equal(3600m, result.Total);
    }

    [Fact]
    public void PeakHours_ApplyFifteenPercentMarkup()
    {
        var result = _service.Calculate(At(12), At(14), 2000m);
        Assert.Equal(4600m, result.Total);
    }

    [Fact]
    public void EveningHours_ApplyTwentyPercentDiscount()
    {
        var result = _service.Calculate(At(18), At(20), 2000m);
        Assert.Equal(3200m, result.Total);
    }

    [Fact]
    public void MixedPeriod_IsSplitIntoSegments()
    {
        var result = _service.Calculate(At(11), At(15), 2000m);
        Assert.Equal(8600m, result.Total);
        Assert.Equal(3, result.Segments.Count);
    }

    private static DateTimeOffset At(int hour) => new(2026, 9, 1, hour, 0, 0, Offset);
}
