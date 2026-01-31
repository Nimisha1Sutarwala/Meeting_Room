using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs;

public class CreateBookingDto
{
    [Required(ErrorMessage = "RoomId is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "RoomId must be greater than 0.")]
    public int RoomId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "StartTime is required.")]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "EndTime is required.")]
    public DateTime EndTime { get; set; }

    [Required(ErrorMessage = "CreatedBy is required.")]
    [StringLength(100, ErrorMessage = "CreatedBy cannot exceed 100 characters.")]
    public string CreatedBy { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "ParticipantCount must be at least 1 if provided.")]
    public int? ParticipantCount { get; set; } // Optional for capacity validation
}
