using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOs;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class BookingService : IBookingService
{
    private readonly MeetingRoomDbContext _context;

    public BookingService(MeetingRoomDbContext context)
    {
        _context = context;
    }

    public async Task<BookingDto> CreateBookingAsync(CreateBookingDto createBookingDto)
    {
        // Validate time
        if (createBookingDto.StartTime >= createBookingDto.EndTime)
        {
            throw new ArgumentException("StartTime must be before EndTime.");
        }

        // Allow bookings at least 1 minute in the future to account for clock differences
        var minimumStartTime = DateTime.UtcNow.AddMinutes(1);
        if (createBookingDto.StartTime < minimumStartTime)
        {
            var currentTime = DateTime.UtcNow;
            throw new ArgumentException($"Cannot book in the past. StartTime must be at least 1 minute in the future. Current UTC: {currentTime:yyyy-MM-dd HH:mm:ss} UTC, Provided: {createBookingDto.StartTime:yyyy-MM-dd HH:mm:ss} UTC");
        }

        // Check if room exists
        var room = await _context.Rooms.FindAsync(createBookingDto.RoomId);
        if (room == null)
        {
            throw new ArgumentException($"Room with Id {createBookingDto.RoomId} not found.");
        }

        // Check capacity (optional bonus feature)
        if (createBookingDto.ParticipantCount.HasValue && createBookingDto.ParticipantCount.Value > room.Capacity)
        {
            throw new ArgumentException($"Participant count ({createBookingDto.ParticipantCount.Value}) exceeds room capacity ({room.Capacity}).");
        }

        // Check for conflicts
        if (await HasBookingConflictAsync(createBookingDto.RoomId, createBookingDto.StartTime, createBookingDto.EndTime))
        {
            throw new InvalidOperationException("Room is already booked for the specified time slot.");
        }

        // Create booking
        var booking = new Booking
        {
            RoomId = createBookingDto.RoomId,
            Title = createBookingDto.Title,
            StartTime = createBookingDto.StartTime,
            EndTime = createBookingDto.EndTime,
            CreatedBy = createBookingDto.CreatedBy,
            CreatedAt = DateTime.UtcNow,
            IsCancelled = false
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        // Load room for response
        await _context.Entry(booking).Reference(b => b.Room).LoadAsync();

        return MapToDto(booking);
    }

    public async Task<BookingDto?> GetBookingByIdAsync(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == id);

        return booking == null ? null : MapToDto(booking);
    }

    public async Task<IEnumerable<BookingDto>> GetBookingsByRoomAsync(int roomId)
    {
        var bookings = await _context.Bookings
            .Include(b => b.Room)
            .Where(b => b.RoomId == roomId && !b.IsCancelled)
            .OrderBy(b => b.StartTime)
            .ToListAsync();

        return bookings.Select(MapToDto);
    }

    public async Task<bool> CancelBookingAsync(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return false;
        }

        booking.IsCancelled = true;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> HasBookingConflictAsync(int roomId, DateTime startTime, DateTime endTime, int? excludeBookingId = null)
    {
        var query = _context.Bookings
            .Where(b => b.RoomId == roomId 
                     && !b.IsCancelled
                     && b.StartTime < endTime 
                     && b.EndTime > startTime);

        if (excludeBookingId.HasValue)
        {
            query = query.Where(b => b.Id != excludeBookingId.Value);
        }

        return await query.AnyAsync();
    }

    private static BookingDto MapToDto(Booking booking)
    {
        return new BookingDto
        {
            Id = booking.Id,
            RoomId = booking.RoomId,
            RoomName = booking.Room.Name,
            Title = booking.Title,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            CreatedBy = booking.CreatedBy,
            CreatedAt = booking.CreatedAt,
            IsCancelled = booking.IsCancelled
        };
    }
}
