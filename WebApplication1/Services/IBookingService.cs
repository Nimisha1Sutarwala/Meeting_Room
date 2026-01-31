using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IBookingService
{
    Task<BookingDto> CreateBookingAsync(CreateBookingDto createBookingDto);
    Task<BookingDto?> GetBookingByIdAsync(int id);
    Task<IEnumerable<BookingDto>> GetBookingsByRoomAsync(int roomId);
    Task<bool> CancelBookingAsync(int id);
    Task<bool> HasBookingConflictAsync(int roomId, DateTime startTime, DateTime endTime, int? excludeBookingId = null);
}
