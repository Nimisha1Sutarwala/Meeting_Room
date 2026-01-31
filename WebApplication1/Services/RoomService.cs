using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class RoomService : IRoomService
{
    private readonly MeetingRoomDbContext _context;

    public RoomService(MeetingRoomDbContext context)
    {
        _context = context;
    }

    public async Task<RoomDto> CreateRoomAsync(CreateRoomDto createRoomDto)
    {
        // Validate required fields
        if (string.IsNullOrWhiteSpace(createRoomDto.Name))
        {
            throw new ArgumentException("Name is required and cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(createRoomDto.Location))
        {
            throw new ArgumentException("Location is required and cannot be empty.");
        }

        if (createRoomDto.Capacity <= 0)
        {
            throw new ArgumentException("Capacity must be greater than 0.");
        }

        var room = new Room
        {
            Name = createRoomDto.Name.Trim(),
            Capacity = createRoomDto.Capacity,
            Location = createRoomDto.Location.Trim()
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return MapToDto(room);
    }

    public async Task<IEnumerable<RoomDto>> GetAllRoomsAsync()
    {
        var rooms = await _context.Rooms.ToListAsync();
        return rooms.Select(MapToDto);
    }

    public async Task<RoomDto?> GetRoomByIdAsync(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        return room == null ? null : MapToDto(room);
    }

    public async Task<bool> DeleteRoomAsync(int id)
    {
        var room = await _context.Rooms
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (room == null)
        {
            return false;
        }

        // Check if room has future bookings
        var hasFutureBookings = room.Bookings
            .Any(b => !b.IsCancelled && b.StartTime > DateTime.UtcNow);

        if (hasFutureBookings)
        {
            throw new InvalidOperationException("Cannot delete room with future bookings.");
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
        return true;
    }

    private static RoomDto MapToDto(Room room)
    {
        return new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Capacity = room.Capacity,
            Location = room.Location
        };
    }
}
