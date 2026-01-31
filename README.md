# Meeting Room Booking API

A RESTful API for managing meeting rooms and bookings with conflict detection and validation.

## Features

- **Room Management**: Create, retrieve, and delete meeting rooms
- **Booking Management**: Create, retrieve, and cancel bookings
- **Conflict Detection**: Prevents overlapping bookings for the same room
- **Time Validation**: Ensures bookings are in the future and have valid time ranges
- **Capacity Validation**: Optional participant count validation against room capacity
- **Delete Protection**: Prevents deletion of rooms with future bookings

## Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB or full SQL Server instance)
- Visual Studio 2022 or VS Code (optional)

## Setup Instructions

### 1. Database Configuration

The application uses SQL Server LocalDB by default. The connection string is configured in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MeetingRoomDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

**To use a different SQL Server instance**, update the connection string in `appsettings.json` or `appsettings.Development.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=MeetingRoomDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;"
}
```

### 2. Install Dependencies

Restore NuGet packages:

```bash
dotnet restore
```

### 3. Create Database

Run the Entity Framework migrations to create the database:

```bash
cd WebApplication1
dotnet ef database update
```

### 4. Run the Application

```bash
cd WebApplication1
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

Swagger UI will be available at:
- `https://localhost:5001/swagger` (in Development mode)

## API Endpoints

### Room Management

#### Create Room
```
POST /api/rooms
Content-Type: application/json

{
  "name": "Conference Room A",
  "capacity": 20,
  "location": "Building 1, Floor 2"
}
```

**Response:** `201 Created` with room details

#### Get All Rooms
```
GET /api/rooms
```

**Response:** `200 OK` with array of rooms

#### Get Room by ID
```
GET /api/rooms/{id}
```

**Response:** `200 OK` with room details or `404 Not Found`

#### Delete Room
```
DELETE /api/rooms/{id}
```

**Response:** `204 No Content` or `400 Bad Request` if room has future bookings

### Booking Management

#### Create Booking
```
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Team Meeting",
  "startTime": "2024-01-15T10:00:00Z",
  "endTime": "2024-01-15T11:00:00Z",
  "createdBy": "john.doe@example.com",
  "participantCount": 15
}
```

**Response:** `201 Created` with booking details

**Note:** 
- Times should be in UTC format (ISO 8601)
- `participantCount` is optional but will be validated against room capacity if provided

#### Get Booking by ID
```
GET /api/bookings/{id}
```

**Response:** `200 OK` with booking details or `404 Not Found`

#### Get Bookings by Room
```
GET /api/bookings/room/{roomId}
```

**Response:** `200 OK` with array of active (non-cancelled) bookings for the room

#### Cancel Booking
```
DELETE /api/bookings/{id}
```

**Response:** `204 No Content` or `404 Not Found`

## Business Rules

### 1. Conflict Detection
- A room cannot be booked if another active booking overlaps in time
- Overlap is detected when: `StartTime < OtherEndTime AND EndTime > OtherStartTime`

### 2. Time Validation
- `StartTime` must be before `EndTime`
- Bookings cannot be created in the past (StartTime must be >= current time)

### 3. Capacity Validation (Optional)
- If `participantCount` is provided, it must not exceed the room's capacity
- Returns `400 Bad Request` if capacity is exceeded

### 4. Delete Protection
- A room cannot be deleted if it has any future bookings (non-cancelled bookings with StartTime > current time)
- Returns `400 Bad Request` with appropriate error message

## Database Schema

### Room Table
- `Id` (int, Primary Key)
- `Name` (string, Required, MaxLength: 200)
- `Capacity` (int, Required)
- `Location` (string, Required, MaxLength: 200)

### Booking Table
- `Id` (int, Primary Key)
- `RoomId` (int, Foreign Key to Room)
- `Title` (string, Required, MaxLength: 200)
- `StartTime` (DateTime, Required)
- `EndTime` (DateTime, Required)
- `CreatedBy` (string, Required, MaxLength: 100)
- `CreatedAt` (DateTime, Required)
- `IsCancelled` (bool, Default: false)

## Assumptions

1. **Time Zone**: All times are stored and processed in UTC. Clients should convert to local time as needed.

2. **CreatedBy Field**: Currently accepts any string value. In a production environment, this would typically be linked to an authentication system.

3. **Soft Delete for Bookings**: Bookings are marked as cancelled (`IsCancelled = true`) rather than being physically deleted, allowing for audit trails.

4. **Cancelled Bookings**: Cancelled bookings are excluded from conflict detection and room booking queries.

5. **Database**: Uses SQL Server LocalDB by default for development. Can be configured for other SQL Server instances.

6. **Capacity Validation**: The `participantCount` field in booking creation is optional. If provided, it's validated against room capacity.

## Testing with Swagger

1. Run the application
2. Navigate to `https://localhost:5001/swagger` (or the configured port)
3. Use the Swagger UI to test all endpoints interactively

## Testing with Postman

Import the following sample requests:

### Create Room
```
POST {{baseUrl}}/api/rooms
Content-Type: application/json

{
  "name": "Conference Room A",
  "capacity": 20,
  "location": "Building 1, Floor 2"
}
```

### Create Booking
```
POST {{baseUrl}}/api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Team Standup",
  "startTime": "2024-12-20T10:00:00Z",
  "endTime": "2024-12-20T10:30:00Z",
  "createdBy": "john.doe@example.com",
  "participantCount": 10
}
```

Replace `{{baseUrl}}` with your API base URL (e.g., `https://localhost:5001`).

## Error Responses

All error responses follow this format:

```json
{
  "error": "Error message description"
}
```

Common HTTP status codes:
- `200 OK`: Successful GET request
- `201 Created`: Successful POST request
- `204 No Content`: Successful DELETE request
- `400 Bad Request`: Validation error or business rule violation
- `404 Not Found`: Resource not found

## Project Structure

```
WebApplication1/
├── Controllers/
│   ├── RoomsController.cs
│   └── BookingsController.cs
├── Data/
│   └── MeetingRoomDbContext.cs
├── DTOs/
│   ├── CreateRoomDto.cs
│   ├── RoomDto.cs
│   ├── CreateBookingDto.cs
│   └── BookingDto.cs
├── Models/
│   ├── Room.cs
│   └── Booking.cs
├── Services/
│   ├── IRoomService.cs
│   ├── RoomService.cs
│   ├── IBookingService.cs
│   └── BookingService.cs
├── Migrations/
│   └── (EF Core migrations)
├── Program.cs
└── appsettings.json
```

## Future Enhancements

- User authentication and authorization
- Recurring bookings support
- Email notifications for bookings
- Room availability search with date range filters
- Booking modification (update existing bookings)
- Room amenities and features
- Booking history and reports
