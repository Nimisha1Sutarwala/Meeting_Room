namespace WebApplication1.Models;

public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public bool IsCancelled { get; set; } = false;
    
    // Navigation property
    public Room Room { get; set; } = null!;
}
