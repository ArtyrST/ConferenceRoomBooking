using ConferenceRoomBooking.Api.Contracts.Bookings;

namespace ConferenceRoomBooking.Api.Services;

public interface IPricingService
{
    PricingResult Calculate(DateTimeOffset startsAt, DateTimeOffset endsAt, decimal hourlyRate);
}

public sealed record PricingResult(decimal Total, IReadOnlyCollection<PricingSegmentResponse> Segments);

public sealed class PricingService : IPricingService
{
    public PricingResult Calculate(DateTimeOffset startsAt, DateTimeOffset endsAt, decimal hourlyRate)
    {
        if (endsAt <= startsAt) throw new ArgumentException("The booking end must be later than the start.");
        if (startsAt.Date != endsAt.Date) throw new ArgumentException("A booking must start and end on the same calendar day.");
        if (startsAt.TimeOfDay < TimeSpan.FromHours(6) || endsAt.TimeOfDay > TimeSpan.FromHours(23))
            throw new ArgumentException("Bookings are allowed from 06:00 to 23:00.");

        var boundaries = new[] { 6, 9, 12, 14, 18, 23 }
            .Select(hour => new DateTimeOffset(startsAt.Year, startsAt.Month, startsAt.Day, hour, 0, 0, startsAt.Offset))
            .Where(point => point > startsAt && point < endsAt)
            .Prepend(startsAt)
            .Append(endsAt)
            .OrderBy(point => point)
            .ToArray();

        var segments = new List<PricingSegmentResponse>();
        for (var i = 0; i < boundaries.Length - 1; i++)
        {
            var segmentStart = boundaries[i];
            var segmentEnd = boundaries[i + 1];
            var multiplier = GetMultiplier(segmentStart.TimeOfDay);
            var hours = (decimal)(segmentEnd - segmentStart).TotalMinutes / 60m;
            var cost = decimal.Round(hourlyRate * hours * multiplier, 2, MidpointRounding.AwayFromZero);
            segments.Add(new PricingSegmentResponse(segmentStart, segmentEnd, multiplier, cost));
        }

        return new PricingResult(segments.Sum(x => x.Cost), segments);
    }

    private static decimal GetMultiplier(TimeSpan time)
    {
        if (time >= TimeSpan.FromHours(12) && time < TimeSpan.FromHours(14)) return 1.15m;
        if (time >= TimeSpan.FromHours(18)) return 0.80m;
        if (time < TimeSpan.FromHours(9)) return 0.90m;
        return 1.00m;
    }
}
