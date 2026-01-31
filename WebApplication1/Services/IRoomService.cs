using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IRoomService
{
    Task<RoomDto> CreateRoomAsync(CreateRoomDto createRoomDto);
    Task<IEnumerable<RoomDto>> GetAllRoomsAsync();
    Task<RoomDto?> GetRoomByIdAsync(int id);
    Task<bool> DeleteRoomAsync(int id);
}
