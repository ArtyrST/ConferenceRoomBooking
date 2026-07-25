# Conference Room Booking API

REST API for managing conference rooms, checking availability, creating bookings and calculating rental cost.

## Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- Swagger/OpenAPI
- xUnit
- Docker Compose

## Features

- Create, read, update and delete conference rooms
- Add paid services to a room
- Search available rooms by period and required capacity
- Reject overlapping bookings
- Calculate price by time interval
- Store the final price at booking time
- Build revenue and occupancy reports
- Protect administrative endpoints with an API key

## Pricing rules

| Period | Multiplier |
|---|---:|
| 06:00–09:00 | 0.90 |
| 09:00–12:00 | 1.00 |
| 12:00–14:00 | 1.15 |
| 14:00–18:00 | 1.00 |
| 18:00–23:00 | 0.80 |

A booking crossing tariff boundaries is split into segments. Selected services are charged once per booking.

## Run with Docker

```bash
docker compose up --build
```

Swagger UI: `http://localhost:8080/swagger`

Administrative requests require:

```http
X-API-Key: change-me
```

## Run locally

Requirements: .NET 8 SDK and PostgreSQL.

```bash
dotnet restore
dotnet run --project src/ConferenceRoomBooking.Api
```

## Tests

```bash
dotnet test
```

## Main endpoints

- `GET /api/rooms`
- `GET /api/rooms/{id}`
- `POST /api/rooms`
- `PUT /api/rooms/{id}`
- `DELETE /api/rooms/{id}`
- `GET /api/rooms/availability?startsAt=...&endsAt=...&capacity=...`
- `POST /api/bookings`
- `GET /api/bookings/{id}`
- `GET /api/reports/summary?from=...&to=...`

## Example booking request

```json
{
  "roomId": "ROOM_ID",
  "startsAt": "2026-09-01T10:00:00+03:00",
  "endsAt": "2026-09-01T14:00:00+03:00",
  "serviceIds": []
}
```

## Design decisions

The application separates HTTP contracts, persistence, domain entities and business services. Price calculation is isolated in `PricingService`; booking rules are handled in `BookingService`. Serializable transactions are used during booking creation to reduce the risk of concurrent double booking. Rooms with booking history are deactivated instead of physically deleted.
