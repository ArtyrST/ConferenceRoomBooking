# Technical decisions

## Booking conflicts

Two bookings conflict when the first starts before the second ends and ends after the second starts. Adjacent bookings are allowed.

## Price calculation

The calculation works with exact minutes rather than only full hours. A period is split at 09:00, 12:00, 14:00 and 18:00. The peak interval has its own multiplier and therefore overrides the standard daytime rate.

## Historical consistency

Booking service names and prices are copied to the booking. Later changes to a room service do not change the amount of an existing booking.

## Deletion

A room without bookings is deleted. A room with booking history is marked inactive so reports and historical records stay valid.

## Security

Room modifications and reports require an API key. In production the key should be stored in a secret manager and replaced with a proper authentication and authorization mechanism when user accounts are introduced.

## Database initialization

The current version uses `EnsureCreated` to keep startup simple for the assignment. For production deployment it should be replaced by versioned EF Core migrations.
