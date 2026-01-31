# Meeting Room Booking API - Test Cases

## Test Environment Setup
- **Base URL**: `https://localhost:5001` (or your configured port)
- **Content-Type**: `application/json`
- All times should be in UTC format (ISO 8601)

---

## 1. Room Management Test Cases

### 1.1 Create Room

#### TC-RM-001: Create Room - Valid Request
**Request:**
```http
POST /api/rooms
Content-Type: application/json

{
  "name": "Conference Room A",
  "capacity": 20,
  "location": "Building 1, Floor 2"
}
```
**Expected Result:** 
- Status: `201 Created`
- Response contains room with `Id`, `Name`, `Capacity`, `Location`
- Save the `Id` for later tests

#### TC-RM-002: Create Room - Missing Required Fields
**Request:**
```http
POST /api/rooms
Content-Type: application/json

{
  "name": "Conference Room B"
}
```
**Expected Result:** 
- Status: `400 Bad Request` or `500 Internal Server Error`
- Error message about missing fields

#### TC-RM-003: Create Room - Empty Name
**Request:**
```http
POST /api/rooms
Content-Type: application/json

{
  "name": "",
  "capacity": 10,
  "location": "Building 1"
}
```
**Expected Result:** 
- Status: `400 Bad Request` or validation error

#### TC-RM-004: Create Room - Zero Capacity
**Request:**
```http
POST /api/rooms
Content-Type: application/json

{
  "name": "Small Room",
  "capacity": 0,
  "location": "Building 1"
}
```
**Expected Result:** 
- Status: `201 Created` (if allowed) or `400 Bad Request` (if validation exists)

#### TC-RM-005: Create Room - Negative Capacity
**Request:**
```http
POST /api/rooms
Content-Type: application/json

{
  "name": "Invalid Room",
  "capacity": -5,
  "location": "Building 1"
}
```
**Expected Result:** 
- Status: `400 Bad Request` or validation error

#### TC-RM-006: Create Room - Very Long Name
**Request:**
```http
POST /api/rooms
Content-Type: application/json

{
  "name": "A".repeat(250),
  "capacity": 10,
  "location": "Building 1"
}
```
**Expected Result:** 
- Status: `400 Bad Request` (if max length validation exists) or `201 Created` (if truncated)

---

### 1.2 Get All Rooms

#### TC-RM-007: Get All Rooms - Empty Database
**Request:**
```http
GET /api/rooms
```
**Expected Result:** 
- Status: `200 OK`
- Response: Empty array `[]`

#### TC-RM-008: Get All Rooms - With Existing Rooms
**Prerequisites:** Create at least 2 rooms first
**Request:**
```http
GET /api/rooms
```
**Expected Result:** 
- Status: `200 OK`
- Response: Array containing all created rooms
- All rooms have valid `Id`, `Name`, `Capacity`, `Location`

---

### 1.3 Get Room by ID

#### TC-RM-009: Get Room by ID - Valid ID
**Prerequisites:** Create a room and note its `Id`
**Request:**
```http
GET /api/rooms/{id}
```
**Expected Result:** 
- Status: `200 OK`
- Response contains room with matching `Id`

#### TC-RM-010: Get Room by ID - Invalid ID (Non-existent)
**Request:**
```http
GET /api/rooms/99999
```
**Expected Result:** 
- Status: `404 Not Found`
- Error message: "Room with Id 99999 not found."

#### TC-RM-011: Get Room by ID - Zero ID
**Request:**
```http
GET /api/rooms/0
```
**Expected Result:** 
- Status: `404 Not Found`

#### TC-RM-012: Get Room by ID - Negative ID
**Request:**
```http
GET /api/rooms/-1
```
**Expected Result:** 
- Status: `404 Not Found` or `400 Bad Request`

---

### 1.4 Delete Room

#### TC-RM-013: Delete Room - Valid ID, No Bookings
**Prerequisites:** Create a room with no bookings
**Request:**
```http
DELETE /api/rooms/{id}
```
**Expected Result:** 
- Status: `204 No Content`
- Room is deleted (verify with GET)

#### TC-RM-014: Delete Room - With Past Bookings Only
**Prerequisites:** 
- Create a room
- Create a booking with past start time
**Request:**
```http
DELETE /api/rooms/{id}
```
**Expected Result:** 
- Status: `204 No Content`
- Room is deleted (past bookings don't prevent deletion)

#### TC-RM-015: Delete Room - With Future Bookings
**Prerequisites:** 
- Create a room
- Create a booking with future start time
**Request:**
```http
DELETE /api/rooms/{id}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Cannot delete room with future bookings."
- Room is NOT deleted

#### TC-RM-016: Delete Room - Invalid ID
**Request:**
```http
DELETE /api/rooms/99999
```
**Expected Result:** 
- Status: `404 Not Found`
- Error message: "Room with Id 99999 not found."

#### TC-RM-017: Delete Room - With Cancelled Future Bookings
**Prerequisites:** 
- Create a room
- Create a future booking
- Cancel the booking
**Request:**
```http
DELETE /api/rooms/{id}
```
**Expected Result:** 
- Status: `204 No Content`
- Room is deleted (cancelled bookings don't prevent deletion)

---

## 2. Booking Management Test Cases

### 2.1 Create Booking

#### TC-BK-001: Create Booking - Valid Request
**Prerequisites:** Create a room and note its `Id`
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Team Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "john.doe@example.com",
  "participantCount": 10
}
```
**Expected Result:** 
- Status: `201 Created`
- Response contains booking with `Id`, `RoomId`, `Title`, `StartTime`, `EndTime`, `CreatedBy`, `CreatedAt`
- `IsCancelled` is `false`

#### TC-BK-002: Create Booking - Without Participant Count
**Prerequisites:** Create a room
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Team Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully (participantCount is optional)

#### TC-BK-003: Create Booking - Invalid Room ID
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 99999,
  "title": "Team Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Room with Id 99999 not found."

#### TC-BK-004: Create Booking - Zero Room ID
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 0,
  "title": "Team Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Room with Id 0 not found."

---

### 2.2 Time Validation Tests

#### TC-BK-005: Create Booking - StartTime After EndTime
**Prerequisites:** Create a room
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Invalid Meeting",
  "startTime": "2026-02-15T11:00:00Z",
  "endTime": "2026-02-15T10:00:00Z",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "StartTime must be before EndTime."

#### TC-BK-006: Create Booking - StartTime Equals EndTime
**Prerequisites:** Create a room
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Invalid Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T10:00:00Z",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "StartTime must be before EndTime."

#### TC-BK-007: Create Booking - Past StartTime
**Prerequisites:** Create a room
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Past Meeting",
  "startTime": "2020-01-01T10:00:00Z",
  "endTime": "2020-01-01T11:00:00Z",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Cannot book in the past. StartTime must be at least 1 minute in the future..."

#### TC-BK-008: Create Booking - StartTime Too Close to Now (Less than 1 minute)
**Prerequisites:** Create a room
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Too Soon Meeting",
  "startTime": "{currentTime + 30 seconds}",
  "endTime": "{currentTime + 1 hour}",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message about booking must be at least 1 minute in the future

#### TC-BK-009: Create Booking - Valid Future Time (More than 1 minute)
**Prerequisites:** Create a room
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Future Meeting",
  "startTime": "{currentTime + 5 minutes}",
  "endTime": "{currentTime + 1 hour 5 minutes}",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully

---

### 2.3 Capacity Validation Tests

#### TC-BK-010: Create Booking - Participant Count Exceeds Capacity
**Prerequisites:** Create a room with capacity 10
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Over Capacity Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "john.doe@example.com",
  "participantCount": 15
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Participant count (15) exceeds room capacity (10)."

#### TC-BK-011: Create Booking - Participant Count Equals Capacity
**Prerequisites:** Create a room with capacity 10
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Full Capacity Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "john.doe@example.com",
  "participantCount": 10
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully (at capacity is allowed)

#### TC-BK-012: Create Booking - Participant Count Less Than Capacity
**Prerequisites:** Create a room with capacity 20
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Under Capacity Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "john.doe@example.com",
  "participantCount": 5
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully

---

### 2.4 Conflict Detection Tests

#### TC-BK-013: Create Booking - No Conflict (Different Rooms)
**Prerequisites:** 
- Create Room 1 and Room 2
- Create a booking for Room 1
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 2,
  "title": "Different Room Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "john.doe@example.com"
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully (different rooms can have overlapping times)

#### TC-BK-014: Create Booking - Conflict (Exact Overlap)
**Prerequisites:** 
- Create a room
- Create Booking 1: 2026-02-15 10:00-11:00
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Conflicting Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "jane.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Room is already booked for the specified time slot."

#### TC-BK-015: Create Booking - Conflict (Partial Overlap - Start Time)
**Prerequisites:** 
- Create a room
- Create Booking 1: 2026-02-15 10:00-11:00
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Overlapping Start",
  "startTime": "2026-02-15T10:30:00Z",
  "endTime": "2026-02-15T11:30:00Z",
  "createdBy": "jane.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Room is already booked for the specified time slot."

#### TC-BK-016: Create Booking - Conflict (Partial Overlap - End Time)
**Prerequisites:** 
- Create a room
- Create Booking 1: 2026-02-15 10:00-11:00
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Overlapping End",
  "startTime": "2026-02-15T09:30:00Z",
  "endTime": "2026-02-15T10:30:00Z",
  "createdBy": "jane.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Room is already booked for the specified time slot."

#### TC-BK-017: Create Booking - Conflict (New Booking Encompasses Existing)
**Prerequisites:** 
- Create a room
- Create Booking 1: 2026-02-15 10:00-11:00
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Encompassing Booking",
  "startTime": "2026-02-15T09:00:00Z",
  "endTime": "2026-02-15T12:00:00Z",
  "createdBy": "jane.doe@example.com"
}
```
**Expected Result:** 
- Status: `400 Bad Request`
- Error message: "Room is already booked for the specified time slot."

#### TC-BK-018: Create Booking - No Conflict (Adjacent - End to Start)
**Prerequisites:** 
- Create a room
- Create Booking 1: 2026-02-15 10:00-11:00
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Adjacent Booking",
  "startTime": "2026-02-15T11:00:00Z",
  "endTime": "2026-02-15T12:00:00Z",
  "createdBy": "jane.doe@example.com"
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully (adjacent bookings are allowed)

#### TC-BK-019: Create Booking - No Conflict (Adjacent - Start to End)
**Prerequisites:** 
- Create a room
- Create Booking 1: 2026-02-15 10:00-11:00
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Before Booking",
  "startTime": "2026-02-15T09:00:00Z",
  "endTime": "2026-02-15T10:00:00Z",
  "createdBy": "jane.doe@example.com"
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully

#### TC-BK-020: Create Booking - No Conflict (Cancelled Booking)
**Prerequisites:** 
- Create a room
- Create Booking 1: 2026-02-15 10:00-11:00
- Cancel Booking 1
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "After Cancelled",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "jane.doe@example.com"
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully (cancelled bookings don't cause conflicts)

---

### 2.5 Get Booking by ID

#### TC-BK-021: Get Booking by ID - Valid ID
**Prerequisites:** Create a booking and note its `Id`
**Request:**
```http
GET /api/bookings/{id}
```
**Expected Result:** 
- Status: `200 OK`
- Response contains booking with matching `Id`
- Includes `RoomName` in response

#### TC-BK-022: Get Booking by ID - Invalid ID
**Request:**
```http
GET /api/bookings/99999
```
**Expected Result:** 
- Status: `404 Not Found`
- Error message: "Booking with Id 99999 not found."

#### TC-BK-023: Get Booking by ID - Cancelled Booking
**Prerequisites:** Create and cancel a booking
**Request:**
```http
GET /api/bookings/{id}
```
**Expected Result:** 
- Status: `200 OK`
- Response contains booking with `IsCancelled: true`

---

### 2.6 Get Bookings by Room

#### TC-BK-024: Get Bookings by Room - Valid Room with Bookings
**Prerequisites:** 
- Create a room
- Create 2-3 bookings for that room
**Request:**
```http
GET /api/bookings/room/{roomId}
```
**Expected Result:** 
- Status: `200 OK`
- Response contains array of bookings for that room
- Only non-cancelled bookings are returned
- Bookings are ordered by `StartTime`

#### TC-BK-025: Get Bookings by Room - Room with No Bookings
**Prerequisites:** Create a room with no bookings
**Request:**
```http
GET /api/bookings/room/{roomId}
```
**Expected Result:** 
- Status: `200 OK`
- Response: Empty array `[]`

#### TC-BK-026: Get Bookings by Room - Room with Cancelled Bookings Only
**Prerequisites:** 
- Create a room
- Create and cancel a booking
**Request:**
```http
GET /api/bookings/room/{roomId}
```
**Expected Result:** 
- Status: `200 OK`
- Response: Empty array `[]` (cancelled bookings are excluded)

#### TC-BK-027: Get Bookings by Room - Invalid Room ID
**Request:**
```http
GET /api/bookings/room/99999
```
**Expected Result:** 
- Status: `200 OK`
- Response: Empty array `[]` (or could be 404, depending on implementation)

---

### 2.7 Cancel Booking

#### TC-BK-028: Cancel Booking - Valid ID
**Prerequisites:** Create a booking
**Request:**
```http
DELETE /api/bookings/{id}
```
**Expected Result:** 
- Status: `204 No Content`
- Booking is cancelled (verify with GET - `IsCancelled` should be `true`)

#### TC-BK-029: Cancel Booking - Invalid ID
**Request:**
```http
DELETE /api/bookings/99999
```
**Expected Result:** 
- Status: `404 Not Found`
- Error message: "Booking with Id 99999 not found."

#### TC-BK-030: Cancel Booking - Already Cancelled
**Prerequisites:** Create and cancel a booking
**Request:**
```http
DELETE /api/bookings/{id}
```
**Expected Result:** 
- Status: `204 No Content` or `404 Not Found`
- (Depends on implementation - may allow re-cancellation or return 404)

#### TC-BK-031: Cancel Booking - After Cancellation, Room Can Be Booked
**Prerequisites:** 
- Create a room
- Create Booking 1: 2026-02-15 10:00-11:00
- Cancel Booking 1
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "New Booking After Cancel",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "new.user@example.com"
}
```
**Expected Result:** 
- Status: `201 Created`
- Booking created successfully (cancelled booking doesn't block)

---

## 3. Integration Test Scenarios

### TC-INT-001: Complete Booking Workflow
1. Create Room → Get Room ID
2. Create Booking → Get Booking ID
3. Get Booking by ID → Verify details
4. Get Bookings by Room → Verify booking appears
5. Cancel Booking
6. Get Bookings by Room → Verify booking is removed from list
7. Create New Booking for same time slot → Should succeed

### TC-INT-002: Room Deletion Workflow
1. Create Room
2. Create Past Booking (startTime in past)
3. Create Future Booking (startTime in future)
4. Try to Delete Room → Should fail (future booking exists)
5. Cancel Future Booking
6. Try to Delete Room → Should succeed

### TC-INT-003: Multiple Rooms, Multiple Bookings
1. Create Room 1, Room 2, Room 3
2. Create overlapping bookings for different rooms
3. Verify all bookings created successfully
4. Verify no conflicts between different rooms

### TC-INT-004: Capacity Validation Across Multiple Bookings
1. Create Room with capacity 10
2. Create Booking 1 with participantCount 5 → Should succeed
3. Create Booking 2 with participantCount 6 → Should succeed (total 11, but per-booking validation)
4. Note: Current implementation validates per booking, not total capacity

---

## 4. Edge Cases and Error Handling

### TC-EDGE-001: Very Long Meeting Duration
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "All Day Meeting",
  "startTime": "2026-02-15T00:00:00Z",
  "endTime": "2026-02-16T00:00:00Z",
  "createdBy": "user@example.com"
}
```
**Expected Result:** 
- Status: `201 Created` (if allowed) or validation error

### TC-EDGE-002: Very Short Meeting Duration
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Quick Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T10:00:01Z",
  "createdBy": "user@example.com"
}
```
**Expected Result:** 
- Status: `201 Created` (if > 1 minute from now) or validation error

### TC-EDGE-003: Special Characters in Title
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "Meeting: Test & Demo <Special>",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "user@example.com"
}
```
**Expected Result:** 
- Status: `201 Created`
- Special characters are handled correctly

### TC-EDGE-004: Unicode Characters
**Request:**
```http
POST /api/rooms
Content-Type: application/json

{
  "name": "会议室 A",
  "capacity": 10,
  "location": "ビル 1"
}
```
**Expected Result:** 
- Status: `201 Created`
- Unicode characters are stored and retrieved correctly

### TC-EDGE-005: SQL Injection Attempt
**Request:**
```http
POST /api/bookings
Content-Type: application/json

{
  "roomId": 1,
  "title": "'; DROP TABLE Bookings; --",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "user@example.com"
}
```
**Expected Result:** 
- Status: `201 Created` (EF Core should prevent SQL injection)
- Title is stored as literal string, not executed

---

## 5. Performance Test Scenarios

### TC-PERF-001: Create Multiple Rooms
- Create 100 rooms
- Measure response time
- Verify all created successfully

### TC-PERF-002: Create Multiple Bookings
- Create 1000 bookings for different rooms
- Measure response time
- Verify conflict detection still works

### TC-PERF-003: Get All Rooms with Many Rooms
- With 1000 rooms in database
- GET /api/rooms
- Measure response time

---

## 6. Test Data Setup

### Sample Rooms
```json
[
  {
    "name": "Conference Room A",
    "capacity": 20,
    "location": "Building 1, Floor 2"
  },
  {
    "name": "Small Meeting Room",
    "capacity": 5,
    "location": "Building 1, Floor 1"
  },
  {
    "name": "Executive Boardroom",
    "capacity": 30,
    "location": "Building 2, Floor 5"
  }
]
```

### Sample Bookings
```json
[
  {
    "roomId": 1,
    "title": "Team Standup",
    "startTime": "2026-02-15T09:00:00Z",
    "endTime": "2026-02-15T09:30:00Z",
    "createdBy": "team.lead@example.com",
    "participantCount": 8
  },
  {
    "roomId": 1,
    "title": "Client Presentation",
    "startTime": "2026-02-15T14:00:00Z",
    "endTime": "2026-02-15T15:30:00Z",
    "createdBy": "sales@example.com",
    "participantCount": 15
  }
]
```

---

## 7. Test Execution Checklist

- [ ] All Room Management tests (TC-RM-001 to TC-RM-017)
- [ ] All Booking Management tests (TC-BK-001 to TC-BK-031)
- [ ] All Integration tests (TC-INT-001 to TC-INT-004)
- [ ] All Edge Cases (TC-EDGE-001 to TC-EDGE-005)
- [ ] Performance tests (if applicable)
- [ ] Verify error messages are user-friendly
- [ ] Verify all HTTP status codes are correct
- [ ] Test with Swagger UI
- [ ] Test with Postman/HTTP client
- [ ] Verify database constraints are enforced
- [ ] Test with different time zones (UTC conversion)

---

## Notes

1. **Time Format**: All times must be in UTC (ISO 8601 format with 'Z' suffix)
2. **Current Time**: Replace `{currentTime}` with actual UTC time when testing
3. **Room IDs**: Use actual room IDs returned from create room API
4. **Booking IDs**: Use actual booking IDs returned from create booking API
5. **Test Order**: Some tests depend on previous tests - execute in order
6. **Cleanup**: Consider cleaning up test data between test runs
