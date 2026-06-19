namespace Lab10_LuzCama.Domain.DTOs.Response;

public class ResponseResponseDTO
{
    public Guid ResponseId { get; set; }
    public Guid TicketId { get; set; }
    public Guid ResponderId { get; set; }
    public string Message { get; set; } = null!;
    public DateTime? CreatedAt { get; set; }
}
