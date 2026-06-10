namespace ProsegurMonitor.Domain.Entities;

public class SecurityAlert
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string DeviceId { get; set; } = string.Empty;
    public string AlertType { get; set; } = string.Empty; // ex: HighTemperature, Intrusion, PanicButton
    public int Severity { get; set; } // 1 to 5
    public string Location { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Message { get; set; } = string.Empty;
}
