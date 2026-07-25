namespace ConferenceRoomBooking.Api.Contracts.Reports;

public sealed record RoomReportItem(Guid RoomId, string RoomName, int BookingCount, decimal BookedHours, decimal Revenue);
public sealed record SummaryReport(DateTimeOffset From, DateTimeOffset To, int BookingCount, decimal BookedHours, decimal Revenue, IReadOnlyCollection<RoomReportItem> Rooms);
