# Quick Test Checklist - Meeting Room Booking API

## ✅ Essential Tests to Run

### 1. Room Management (Must Test)

- [ ] **Create Room** - POST `/api/rooms` with valid data
- [ ] **Get All Rooms** - GET `/api/rooms` (should return created rooms)
- [ ] **Get Room by ID** - GET `/api/rooms/{id}` (use ID from create)
- [ ] **Get Room - Invalid ID** - GET `/api/rooms/999` (should return 404)
- [ ] **Delete Room - No Bookings** - DELETE `/api/rooms/{id}` (should succeed)
- [ ] **Delete Room - With Future Booking** - Should fail with error

### 2. Booking Management (Must Test)

#### Basic Operations
- [ ] **Create Booking** - POST `/api/bookings` with valid future time
- [ ] **Get Booking by ID** - GET `/api/bookings/{id}`
- [ ] **Get Bookings by Room** - GET `/api/bookings/room/{roomId}`
- [ ] **Cancel Booking** - DELETE `/api/bookings/{id}`

#### Validation Tests
- [ ] **Invalid Room ID** - Should return "Room not found"
- [ ] **Past Time** - Should return "Cannot book in the past"
- [ ] **StartTime >= EndTime** - Should return "StartTime must be before EndTime"
- [ ] **Time Too Close** - Less than 1 minute in future should fail

#### Conflict Detection
- [ ] **Exact Overlap** - Two bookings same time should fail
- [ ] **Partial Overlap** - Overlapping times should fail
- [ ] **No Conflict** - Adjacent bookings should succeed
- [ ] **Different Rooms** - Same time, different rooms should succeed
- [ ] **After Cancellation** - Can book same time after cancelling previous

#### Capacity Validation
- [ ] **Exceeds Capacity** - participantCount > room capacity should fail
- [ ] **Within Capacity** - participantCount <= capacity should succeed
- [ ] **No Participant Count** - Should succeed (optional field)

---

## 🚀 Quick Test Sequence

### Step 1: Setup
```http
POST /api/rooms
{
  "name": "Test Room",
  "capacity": 10,
  "location": "Test Location"
}
```
**Save the `id` from response (e.g., `id: 1`)**

### Step 2: Create Booking
```http
POST /api/bookings
{
  "roomId": 1,
  "title": "Test Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "test@example.com",
  "participantCount": 5
}
```
**Should return 201 Created**

### Step 3: Test Conflict
```http
POST /api/bookings
{
  "roomId": 1,
  "title": "Conflicting Meeting",
  "startTime": "2026-02-15T10:30:00Z",
  "endTime": "2026-02-15T11:30:00Z",
  "createdBy": "test2@example.com"
}
```
**Should return 400 Bad Request - "Room is already booked"**

### Step 4: Verify Bookings
```http
GET /api/bookings/room/1
```
**Should return array with 1 booking**

### Step 5: Cancel Booking
```http
DELETE /api/bookings/{id}
```
**Should return 204 No Content**

### Step 6: Verify After Cancel
```http
GET /api/bookings/room/1
```
**Should return empty array []**

### Step 7: Test Delete Protection
```http
POST /api/bookings
{
  "roomId": 1,
  "title": "Future Meeting",
  "startTime": "2026-12-31T10:00:00Z",
  "endTime": "2026-12-31T11:00:00Z",
  "createdBy": "test@example.com"
}
```

```http
DELETE /api/rooms/1
```
**Should return 400 Bad Request - "Cannot delete room with future bookings"**

---

## 📋 Common Test Scenarios

### Scenario 1: Happy Path
1. Create Room ✅
2. Create Booking ✅
3. Get Booking ✅
4. Cancel Booking ✅
5. Delete Room ✅

### Scenario 2: Conflict Detection
1. Create Room ✅
2. Create Booking 1 (10:00-11:00) ✅
3. Try to Create Booking 2 (10:30-11:30) ❌ Should fail
4. Create Booking 2 (11:00-12:00) ✅ Should succeed

### Scenario 3: Capacity Validation
1. Create Room (capacity: 5) ✅
2. Create Booking (participantCount: 10) ❌ Should fail
3. Create Booking (participantCount: 5) ✅ Should succeed

### Scenario 4: Time Validation
1. Create Room ✅
2. Create Booking (past time) ❌ Should fail
3. Create Booking (startTime = endTime) ❌ Should fail
4. Create Booking (startTime > endTime) ❌ Should fail
5. Create Booking (valid future time) ✅ Should succeed

---

## 🔍 What to Check

### Response Codes
- ✅ `201 Created` - Successful creation
- ✅ `200 OK` - Successful retrieval
- ✅ `204 No Content` - Successful deletion
- ❌ `400 Bad Request` - Validation errors
- ❌ `404 Not Found` - Resource not found

### Error Messages
- Should be clear and descriptive
- Should include relevant details (current time, provided time, etc.)
- Should help user understand what went wrong

### Data Validation
- Required fields are enforced
- Data types are validated
- Business rules are enforced

---

## 🐛 Common Issues to Test

1. **Room ID 0** - Should fail (room doesn't exist)
2. **Past bookings** - Should fail with clear message
3. **Time too close** - Less than 1 minute should fail
4. **Overlapping times** - Should be detected and prevented
5. **Capacity exceeded** - Should be validated
6. **Delete with bookings** - Should be prevented if future bookings exist

---

## 📝 Test Data Examples

### Valid Room
```json
{
  "name": "Conference Room A",
  "capacity": 20,
  "location": "Building 1, Floor 2"
}
```

### Valid Booking (Future)
```json
{
  "roomId": 1,
  "title": "Team Meeting",
  "startTime": "2026-02-15T10:00:00Z",
  "endTime": "2026-02-15T11:00:00Z",
  "createdBy": "user@example.com",
  "participantCount": 10
}
```

### Invalid Booking (Past)
```json
{
  "roomId": 1,
  "title": "Past Meeting",
  "startTime": "2020-01-01T10:00:00Z",
  "endTime": "2020-01-01T11:00:00Z",
  "createdBy": "user@example.com"
}
```

---

## ⚡ Quick Swagger Test

1. Open Swagger UI: `https://localhost:5001/swagger`
2. Test in this order:
   - POST `/api/rooms` → Get room ID
   - POST `/api/bookings` → Create booking
   - GET `/api/bookings/{id}` → Verify booking
   - GET `/api/bookings/room/{roomId}` → See all bookings
   - DELETE `/api/bookings/{id}` → Cancel booking
   - DELETE `/api/rooms/{id}` → Delete room

---

## 🎯 Priority Tests (If Limited Time)

**Must Test These 5:**
1. ✅ Create Room → Create Booking → Get Booking
2. ✅ Conflict Detection (overlapping times)
3. ✅ Past Time Validation
4. ✅ Capacity Validation
5. ✅ Delete Room with Future Booking (should fail)

If these 5 pass, the core functionality is working! 🎉
